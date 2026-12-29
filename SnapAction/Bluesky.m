#import "Bluesky.h"
#import <Security/Security.h>
#define DEFAULTS [NSUserDefaults standardUserDefaults]
@implementation Bluesky
+ (Bluesky *)shared { static Bluesky *b; static dispatch_once_t o; dispatch_once(&o, ^{ b = [Bluesky new]; }); return b; }
- (NSMutableDictionary *)query {
    return [@{(__bridge id)kSecClass: (__bridge id)kSecClassGenericPassword, (__bridge id)kSecAttrService: @"SnapActionBluesky"} mutableCopy];
}
- (NSDictionary *)credentials {
    NSMutableDictionary *q = [self query]; q[(__bridge id)kSecReturnData] = @YES;
    CFTypeRef out = NULL;
    if (SecItemCopyMatching((__bridge CFDictionaryRef)q, &out) != errSecSuccess) return nil;
    NSData *data = CFBridgingRelease(out);
    id value = [NSJSONSerialization JSONObjectWithData:data options:0 error:NULL];
    if ([value isKindOfClass:[NSDictionary class]] &&
        [value[@"accessJwt"] isKindOfClass:[NSString class]]) return value;
    NSString *legacyToken = [[NSString alloc] initWithData:data encoding:NSUTF8StringEncoding];
    return legacyToken.length ? @{@"accessJwt": legacyToken} : nil;
}
- (NSString *)token { return [self credentials][@"accessJwt"]; }
- (NSString *)handle { return [[self token] length] ? [DEFAULTS stringForKey:@"bskyHandle"] : nil; }
- (void)say:(NSString *)m { [[[UIAlertView alloc] initWithTitle:@"Bluesky" message:m delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show]; }
- (void)changed { [[NSNotificationCenter defaultCenter] postNotificationName:@"bskyChanged" object:nil]; }
- (void)send:(NSMutableURLRequest *)r done:(void (^)(NSDictionary *, NSString *))done {
    [NSURLConnection sendAsynchronousRequest:r queue:[NSOperationQueue mainQueue] completionHandler:^(NSURLResponse *res, NSData *d, NSError *e) {
        id value = d.length ? [NSJSONSerialization JSONObjectWithData:d options:0 error:NULL] : nil;
        NSDictionary *j = [value isKindOfClass:[NSDictionary class]] ? value : nil;
        NSInteger status = [(NSHTTPURLResponse *)res statusCode];
        if (!e && status >= 200 && status < 300) {
            if (d.length && !j) { done(nil, @"Bluesky returned an unexpected response."); return; }
            done(j ?: @{}, nil);
            return;
        }
        NSString *message = [j[@"message"] isKindOfClass:[NSString class]] ? j[@"message"] : nil;
        if (!message.length) message = e.localizedDescription;
        if (!message.length) message = status ? [NSString stringWithFormat:@"Request failed (HTTP %ld).", (long)status] : @"Request failed.";
        done(nil, message);
    }];
}
- (NSMutableURLRequest *)request:(NSString *)url {
    NSMutableURLRequest *r = [NSMutableURLRequest requestWithURL:[NSURL URLWithString:url]];
    r.timeoutInterval = 30;
    return r;
}
- (void)signIn {
    UIAlertView *a = [[UIAlertView alloc] initWithTitle:@"Sign in to Bluesky" message:@"Use an app password, never your main password." delegate:self cancelButtonTitle:@"Cancel" otherButtonTitles:@"Sign in", nil];
    a.alertViewStyle = UIAlertViewStyleLoginAndPasswordInput;
    [a textFieldAtIndex:0].placeholder = @"name.bsky.social";
    [a textFieldAtIndex:0].autocapitalizationType = UITextAutocapitalizationTypeNone;
    [a textFieldAtIndex:1].placeholder = @"xxxx-xxxx-xxxx-xxxx";
    [a show];
}
- (void)alertView:(UIAlertView *)a clickedButtonAtIndex:(NSInteger)i {
    if (i == a.cancelButtonIndex) return;
    NSString *user = [[a textFieldAtIndex:0].text stringByTrimmingCharactersInSet:[NSCharacterSet characterSetWithCharactersInString:@" @"]];
    NSString *pass = [a textFieldAtIndex:1].text;
    // Refuses anything not shaped like an app password, so a main password is never sent.
    NSPredicate *shape = [NSPredicate predicateWithFormat:@"SELF MATCHES %@", @"[A-Za-z0-9]{4}(-[A-Za-z0-9]{4}){3}"];
    if (!user.length || ![shape evaluateWithObject:pass]) { [self say:@"Enter your handle and an app password (Bluesky Settings > App Passwords)."]; return; }
    NSMutableURLRequest *r = [self request:@"https://bsky.social/xrpc/com.atproto.server.createSession"];
    r.HTTPMethod = @"POST";
    [r setValue:@"application/json" forHTTPHeaderField:@"Content-Type"];
    r.HTTPBody = [NSJSONSerialization dataWithJSONObject:@{@"identifier": user, @"password": pass} options:0 error:NULL];
    [self send:r done:^(NSDictionary *j, NSString *error) {
        if (error) { [self say:error]; return; }
        NSString *access = [j[@"accessJwt"] isKindOfClass:[NSString class]] ? j[@"accessJwt"] : nil;
        NSString *refresh = [j[@"refreshJwt"] isKindOfClass:[NSString class]] ? j[@"refreshJwt"] : nil;
        NSString *handle = [j[@"handle"] isKindOfClass:[NSString class]] ? j[@"handle"] : nil;
        NSString *did = [j[@"did"] isKindOfClass:[NSString class]] ? j[@"did"] : nil;
        if (!access.length || !refresh.length || !handle.length || !did.length) { [self say:@"Bluesky returned an incomplete sign-in response."]; return; }
        NSData *credentialData = [NSJSONSerialization dataWithJSONObject:@{@"accessJwt": access, @"refreshJwt": refresh} options:0 error:NULL];
        if (!credentialData) { [self say:@"Could not prepare the sign-in securely."]; return; }
        NSDictionary *attributes = @{(__bridge id)kSecValueData: credentialData,
                                     (__bridge id)kSecAttrAccessible: (__bridge id)kSecAttrAccessibleWhenUnlockedThisDeviceOnly};
        OSStatus saveStatus = SecItemUpdate((__bridge CFDictionaryRef)[self query], (__bridge CFDictionaryRef)attributes);
        if (saveStatus == errSecItemNotFound) {
            NSMutableDictionary *q = [self query];
            [q addEntriesFromDictionary:attributes];
            saveStatus = SecItemAdd((__bridge CFDictionaryRef)q, NULL);
        }
        if (saveStatus != errSecSuccess) { [self say:@"Could not save the sign-in."]; return; }
        [DEFAULTS setObject:handle forKey:@"bskyHandle"];
        [DEFAULTS setObject:did forKey:@"bskyDid"];
        [DEFAULTS synchronize];
        [self changed];
        [self importPosts];
    }];
}
- (void)signOut {
    NSDictionary *credentials = [self credentials];
    NSString *access = [credentials[@"accessJwt"] isKindOfClass:[NSString class]] ? credentials[@"accessJwt"] : nil;
    NSString *refresh = [credentials[@"refreshJwt"] isKindOfClass:[NSString class]] ? credentials[@"refreshJwt"] : nil;
    void (^revoke)(NSString *) = ^(NSString *jwt) {
        if (!jwt.length) return;
        NSMutableURLRequest *r = [self request:@"https://bsky.social/xrpc/com.atproto.server.deleteSession"];
        r.HTTPMethod = @"POST";
        [r setValue:[@"Bearer " stringByAppendingString:jwt] forHTTPHeaderField:@"Authorization"];
        [self send:r done:^(NSDictionary *j, NSString *error) {
            if (error) [self say:@"Signed out on this device, but Bluesky could not revoke the online session."];
        }];
    };
    if (refresh.length) {
        NSMutableURLRequest *r = [self request:@"https://bsky.social/xrpc/com.atproto.server.refreshSession"];
        r.HTTPMethod = @"POST";
        [r setValue:[@"Bearer " stringByAppendingString:refresh] forHTTPHeaderField:@"Authorization"];
        [self send:r done:^(NSDictionary *j, NSString *error) {
            NSString *freshAccess = [j[@"accessJwt"] isKindOfClass:[NSString class]] ? j[@"accessJwt"] : nil;
            revoke(freshAccess.length ? freshAccess : access);
            if (error && !access.length) [self say:@"Signed out on this device, but Bluesky could not revoke the online session."];
        }];
    } else {
        revoke(access);
    }
    SecItemDelete((__bridge CFDictionaryRef)[self query]);
    [DEFAULTS removeObjectForKey:@"bskyHandle"];
    [DEFAULTS removeObjectForKey:@"bskyDid"];
    [DEFAULTS synchronize];
    [self changed];
}
- (void)importPosts {
    NSString *did = [DEFAULTS stringForKey:@"bskyDid"];
    if (!did.length) { [self say:@"Sign in to Bluesky before refreshing posts."]; return; }
    NSString *actor = [did stringByAddingPercentEscapesUsingEncoding:NSUTF8StringEncoding];
    NSString *url = [NSString stringWithFormat:@"https://public.api.bsky.app/xrpc/app.bsky.feed.getAuthorFeed?actor=%@&limit=50&filter=posts_no_replies", actor];
    [self send:[self request:url] done:^(NSDictionary *j, NSString *error) {
        if (error) { [self say:error]; return; }
        if (![j[@"feed"] isKindOfClass:[NSArray class]]) { [self say:@"Bluesky returned an unexpected posts response."]; return; }
        NSMutableArray *fresh = [NSMutableArray array];
        for (id value in j[@"feed"]) {
            if (![value isKindOfClass:[NSDictionary class]]) continue;
            NSDictionary *item = value;
            if (item[@"reason"]) continue;   // skip reposts
            NSDictionary *p = [item[@"post"] isKindOfClass:[NSDictionary class]] ? item[@"post"] : nil;
            NSDictionary *rec = [p[@"record"] isKindOfClass:[NSDictionary class]] ? p[@"record"] : nil;
            NSString *uri = [p[@"uri"] isKindOfClass:[NSString class]] ? p[@"uri"] : nil;
            if (!uri.length || !rec) continue;
            NSString *text = [rec[@"text"] isKindOfClass:[NSString class]] ? rec[@"text"] : @"";
            NSString *date = [rec[@"createdAt"] isKindOfClass:[NSString class]] ? rec[@"createdAt"] : @"";
            [fresh addObject:@{@"uri": uri, @"text": text, @"date": [date substringToIndex:MIN((NSUInteger)10, date.length)]}];
        }
        NSArray *uris = [fresh valueForKey:@"uri"];
        NSArray *oldPosts = [DEFAULTS arrayForKey:@"snapPosts"] ?: @[];
        for (NSDictionary *old in oldPosts)
            if (!old[@"uri"] || ![uris containsObject:old[@"uri"]]) [fresh addObject:old];
        [DEFAULTS setObject:fresh forKey:@"snapPosts"];
        [DEFAULTS synchronize];
        [[NSNotificationCenter defaultCenter] postNotificationName:@"snapPostsChanged" object:nil];
        [self say:@"Your recent posts are in the Posts tab."];
    }];
}
@end
