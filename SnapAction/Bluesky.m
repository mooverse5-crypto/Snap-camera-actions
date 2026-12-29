#import "Bluesky.h"
#import <Security/Security.h>
#define DEFAULTS [NSUserDefaults standardUserDefaults]
@implementation Bluesky
+ (Bluesky *)shared { static Bluesky *b; static dispatch_once_t o; dispatch_once(&o, ^{ b = [Bluesky new]; }); return b; }
- (NSMutableDictionary *)query {
    return [@{(__bridge id)kSecClass: (__bridge id)kSecClassGenericPassword, (__bridge id)kSecAttrService: @"SnapActionBluesky"} mutableCopy];
}
- (NSString *)token {
    NSMutableDictionary *q = [self query]; q[(__bridge id)kSecReturnData] = @YES;
    CFTypeRef out = NULL;
    if (SecItemCopyMatching((__bridge CFDictionaryRef)q, &out) != errSecSuccess) return nil;
    return [[NSString alloc] initWithData:CFBridgingRelease(out) encoding:NSUTF8StringEncoding];
}
- (NSString *)handle { return [self token] ? [DEFAULTS stringForKey:@"bskyHandle"] : nil; }
- (void)say:(NSString *)m { [[[UIAlertView alloc] initWithTitle:@"Bluesky" message:m delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show]; }
- (void)changed { [[NSNotificationCenter defaultCenter] postNotificationName:@"bskyChanged" object:nil]; }
- (void)send:(NSMutableURLRequest *)r done:(void (^)(NSDictionary *, NSString *))done {
    [NSURLConnection sendAsynchronousRequest:r queue:[NSOperationQueue mainQueue] completionHandler:^(NSURLResponse *res, NSData *d, NSError *e) {
        NSDictionary *j = d.length ? [NSJSONSerialization JSONObjectWithData:d options:0 error:NULL] : nil;
        if ([(NSHTTPURLResponse *)res statusCode] == 200) done(j ?: @{}, nil);
        else done(nil, j[@"message"] ?: e.localizedDescription ?: @"Request failed.");
    }];
}
- (NSMutableURLRequest *)request:(NSString *)url { return [NSMutableURLRequest requestWithURL:[NSURL URLWithString:url]]; }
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
        SecItemDelete((__bridge CFDictionaryRef)[self query]);
        NSMutableDictionary *q = [self query];
        q[(__bridge id)kSecValueData] = [j[@"refreshJwt"] dataUsingEncoding:NSUTF8StringEncoding];
        q[(__bridge id)kSecAttrAccessible] = (__bridge id)kSecAttrAccessibleWhenUnlockedThisDeviceOnly;
        if (SecItemAdd((__bridge CFDictionaryRef)q, NULL) != errSecSuccess) { [self say:@"Could not save the sign-in."]; return; }
        [DEFAULTS setObject:j[@"handle"] forKey:@"bskyHandle"];
        [DEFAULTS setObject:j[@"did"] forKey:@"bskyDid"];
        [DEFAULTS synchronize];
        [self changed];
        [self importPosts];
    }];
}
- (void)signOut {
    NSMutableURLRequest *r = [self request:@"https://bsky.social/xrpc/com.atproto.server.deleteSession"];
    r.HTTPMethod = @"POST";
    [r setValue:[@"Bearer " stringByAppendingString:[self token] ?: @""] forHTTPHeaderField:@"Authorization"];
    [self send:r done:^(NSDictionary *j, NSString *error) {}];
    SecItemDelete((__bridge CFDictionaryRef)[self query]);
    [self changed];
}
- (void)importPosts {
    NSString *url = [NSString stringWithFormat:@"https://public.api.bsky.app/xrpc/app.bsky.feed.getAuthorFeed?actor=%@&limit=50&filter=posts_no_replies", [DEFAULTS stringForKey:@"bskyDid"]];
    [self send:[self request:url] done:^(NSDictionary *j, NSString *error) {
        if (error) { [self say:error]; return; }
        NSMutableArray *fresh = [NSMutableArray array];
        for (NSDictionary *item in j[@"feed"]) {
            if (item[@"reason"]) continue;   // skip reposts
            NSDictionary *p = item[@"post"], *rec = p[@"record"];
            NSString *date = rec[@"createdAt"] ?: @"";
            [fresh addObject:@{@"uri": p[@"uri"], @"text": rec[@"text"] ?: @"", @"date": [date substringToIndex:MIN((NSUInteger)10, date.length)]}];
        }
        NSArray *uris = [fresh valueForKey:@"uri"];
        for (NSDictionary *old in [DEFAULTS arrayForKey:@"snapPosts"])
            if (!old[@"uri"] || ![uris containsObject:old[@"uri"]]) [fresh addObject:old];
        [DEFAULTS setObject:fresh forKey:@"snapPosts"];
        [DEFAULTS synchronize];
        [[NSNotificationCenter defaultCenter] postNotificationName:@"snapPostsChanged" object:nil];
        [self say:@"Your recent posts are in the Posts tab."];
    }];
}
@end
