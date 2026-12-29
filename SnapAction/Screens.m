#import "Screens.h"
#import "Theme.h"
#import "Bluesky.h"
#import <QuartzCore/QuartzCore.h>

// ---- local storage ----
static NSArray *Load(NSString *k) { return [[NSUserDefaults standardUserDefaults] arrayForKey:k] ?: @[]; }
static void Save(NSString *k, id v) {
    [[NSUserDefaults standardUserDefaults] setObject:v forKey:k];
    [[NSUserDefaults standardUserDefaults] synchronize];
}
static NSString *PathFor(NSString *file) {
    NSString *d = [NSSearchPathForDirectoriesInDomains(NSDocumentDirectory, NSUserDomainMask, YES) lastObject];
    return [d stringByAppendingPathComponent:file];
}
static void AddMessage(NSDictionary *m) {
    Save(@"messages", [@[m] arrayByAddingObjectsFromArray:Load(@"messages")]);
    [[NSNotificationCenter defaultCenter] postNotificationName:@"changed" object:nil];
}
static NSInteger Seconds(void) { return [[NSUserDefaults standardUserDefaults] integerForKey:@"secs"] ?: 5; }

// ---- inbox: hold a row to view ----
@implementation InboxVC { UIImageView *viewer; UILabel *count; NSTimer *timer; NSInteger left; NSDictionary *current; }
- (id)initWithStyle:(UITableViewStyle)s {
    if ((self = [super initWithStyle:s])) {
        self.title = @"Inbox";
        [[NSNotificationCenter defaultCenter] addObserver:self.tableView selector:@selector(reloadData) name:@"changed" object:nil];
    }
    return self;
}
- (void)viewDidLoad {
    [super viewDidLoad];
    UIView *bg = [UIView new]; bg.backgroundColor = [Theme backdrop];
    self.tableView.backgroundView = bg;
    [self.tableView addGestureRecognizer:[[UILongPressGestureRecognizer alloc] initWithTarget:self action:@selector(hold:)]];
}
- (NSInteger)tableView:(UITableView *)t numberOfRowsInSection:(NSInteger)s { return Load(@"messages").count; }
- (void)tableView:(UITableView *)t willDisplayCell:(UITableViewCell *)c forRowAtIndexPath:(NSIndexPath *)ip { c.backgroundColor = [UIColor colorWithWhite:1 alpha:0.93]; }
- (UITableViewCell *)tableView:(UITableView *)t cellForRowAtIndexPath:(NSIndexPath *)ip {
    UITableViewCell *c = [t dequeueReusableCellWithIdentifier:@"m"] ?: [[UITableViewCell alloc] initWithStyle:UITableViewCellStyleSubtitle reuseIdentifier:@"m"];
    NSDictionary *m = Load(@"messages")[ip.row];
    BOOL incoming = [m[@"incoming"] boolValue], gone = [m[@"gone"] boolValue];
    c.textLabel.text = m[@"friend"];
    c.textLabel.backgroundColor = c.detailTextLabel.backgroundColor = [UIColor clearColor];
    c.detailTextLabel.text = gone ? @"Poof! Opened" : incoming ? @"Press and hold to view" : @"Sent";
    return c;
}
- (void)hold:(UILongPressGestureRecognizer *)g {
    if (g.state == UIGestureRecognizerStateBegan) {
        NSIndexPath *ip = [self.tableView indexPathForRowAtPoint:[g locationInView:self.tableView]];
        if (!ip) return;
        NSDictionary *m = Load(@"messages")[ip.row];
        if (![m[@"incoming"] boolValue] || [m[@"gone"] boolValue]) return;
        current = m; left = [m[@"secs"] integerValue];
        viewer = [[UIImageView alloc] initWithFrame:self.view.window.bounds];
        viewer.backgroundColor = [UIColor blackColor];
        viewer.contentMode = UIViewContentModeScaleAspectFit;
        viewer.image = [UIImage imageWithContentsOfFile:PathFor(m[@"file"])];
        count = [[UILabel alloc] initWithFrame:CGRectMake(viewer.bounds.size.width-60, 30, 44, 44)];
        count.backgroundColor = [Theme candy]; count.textAlignment = NSTextAlignmentCenter;
        count.text = [NSString stringWithFormat:@"%ld", (long)left];
        [viewer addSubview:count];
        [self.view.window addSubview:viewer];
        timer = [NSTimer scheduledTimerWithTimeInterval:1 target:self selector:@selector(tick) userInfo:nil repeats:YES];
    } else if (g.state == UIGestureRecognizerStateEnded || g.state == UIGestureRecognizerStateCancelled) {
        [self burn];
    }
}
- (void)tick {
    if (--left <= 0) [self burn];
    else count.text = [NSString stringWithFormat:@"%ld", (long)left];
}
- (void)burn {
    if (!current) return;
    [timer invalidate]; [viewer removeFromSuperview];
    NSMutableArray *all = [Load(@"messages") mutableCopy];
    NSUInteger i = [all indexOfObject:current];
    if (i != NSNotFound) {
        NSMutableDictionary *m = [current mutableCopy]; m[@"gone"] = @YES; all[i] = m;
        [[NSFileManager defaultManager] removeItemAtPath:PathFor(m[@"file"]) error:NULL];
        Save(@"messages", all);
    }
    current = nil; [self.tableView reloadData];
}
@end

// ---- camera ----
@implementation CameraVC { UIImage *photo; }
- (id)init { if ((self = [super init])) self.title = @"Camera"; return self; }
- (void)viewDidLoad {
    [super viewDidLoad];
    self.view.backgroundColor = [Theme backdrop];
    UIButton *b = [UIButton buttonWithType:UIButtonTypeCustom];
    b.frame = CGRectMake(110, 130, 100, 100);
    b.backgroundColor = [UIColor blackColor];
    b.layer.cornerRadius = 50; b.layer.borderWidth = 6;
    b.layer.borderColor = [Theme candy].CGColor;
    b.layer.shadowOpacity = 0.6; b.layer.shadowOffset = CGSizeMake(0, 3);
    [b setTitle:@"Snap it" forState:UIControlStateNormal];
    [b addTarget:self action:@selector(shoot) forControlEvents:UIControlEventTouchUpInside];
    [self.view addSubview:b];
}
- (void)shoot {
    UIImagePickerController *p = [UIImagePickerController new];
    p.sourceType = [UIImagePickerController isSourceTypeAvailable:UIImagePickerControllerSourceTypeCamera]
        ? UIImagePickerControllerSourceTypeCamera : UIImagePickerControllerSourceTypePhotoLibrary;
    p.delegate = self;
    [self presentViewController:p animated:YES completion:nil];
}
- (void)imagePickerController:(UIImagePickerController *)p didFinishPickingMediaWithInfo:(NSDictionary *)info {
    photo = info[UIImagePickerControllerOriginalImage];
    [self dismissViewControllerAnimated:YES completion:^{
        if (!photo) return;
        UIActionSheet *s = [[UIActionSheet alloc] initWithTitle:@"Send to" delegate:self cancelButtonTitle:nil destructiveButtonTitle:nil otherButtonTitles:nil];
        NSArray *friends = Load(@"friends").count ? Load(@"friends") : @[@"Demo Friend"];
        for (NSString *f in friends) [s addButtonWithTitle:f];
        s.cancelButtonIndex = [s addButtonWithTitle:@"Cancel"];
        [s showFromTabBar:self.tabBarController.tabBar];
    }];
}
- (void)imagePickerControllerDidCancel:(UIImagePickerController *)p {
    photo = nil;
    [self dismissViewControllerAnimated:YES completion:nil];
}
- (void)actionSheet:(UIActionSheet *)s clickedButtonAtIndex:(NSInteger)i {
    if (i == s.cancelButtonIndex || i < 0) return;
    NSString *friend = [s buttonTitleAtIndex:i];
    NSData *jpg = UIImageJPEGRepresentation(photo, 0.6);
    if (!jpg.length) {
        [[[UIAlertView alloc] initWithTitle:@"Snap unavailable" message:@"The photo could not be prepared." delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show];
        return;
    }
    NSString *out = [[[NSProcessInfo processInfo] globallyUniqueString] stringByAppendingString:@".jpg"];
    NSString *back = [@"r" stringByAppendingString:out];
    if (![jpg writeToFile:PathFor(out) atomically:YES] || ![jpg writeToFile:PathFor(back) atomically:YES]) {
        [[NSFileManager defaultManager] removeItemAtPath:PathFor(out) error:NULL];
        [[NSFileManager defaultManager] removeItemAtPath:PathFor(back) error:NULL];
        [[[UIAlertView alloc] initWithTitle:@"Snap unavailable" message:@"The photo could not be saved." delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show];
        return;
    }
    AddMessage(@{@"friend": friend, @"file": out, @"secs": @(Seconds()), @"incoming": @NO});
    NSDictionary *reply = @{@"friend": friend, @"file": back, @"secs": @(Seconds()), @"incoming": @YES};
    dispatch_after(dispatch_time(DISPATCH_TIME_NOW, 5 * NSEC_PER_SEC), dispatch_get_main_queue(), ^{ AddMessage(reply); });
}
@end

// ---- profile, friends, settings ----
@implementation MeVC
- (id)initWithStyle:(UITableViewStyle)s { if ((self = [super initWithStyle:s])) self.title = @"Me"; return self; }
- (void)viewDidLoad {
    [super viewDidLoad];
    UIView *bg = [UIView new]; bg.backgroundColor = [Theme backdrop];
    self.tableView.backgroundView = bg;
    self.navigationItem.rightBarButtonItem = [[UIBarButtonItem alloc] initWithBarButtonSystemItem:UIBarButtonSystemItemAdd target:self action:@selector(add)];
}
- (NSInteger)numberOfSectionsInTableView:(UITableView *)t { return 3; }
- (NSString *)tableView:(UITableView *)t titleForHeaderInSection:(NSInteger)s { return @[@"Username", @"View time (tap to change)", @"Friends (+ to add)"][s]; }
- (UIView *)tableView:(UITableView *)t viewForHeaderInSection:(NSInteger)s {
    UILabel *l = [UILabel new];
    l.text = [@"  " stringByAppendingString:[self tableView:t titleForHeaderInSection:s]];
    l.backgroundColor = [UIColor blackColor]; l.textColor = [UIColor whiteColor];
    l.font = [UIFont boldSystemFontOfSize:15];
    return l;
}
- (CGFloat)tableView:(UITableView *)t heightForHeaderInSection:(NSInteger)s { return 28; }
- (NSInteger)tableView:(UITableView *)t numberOfRowsInSection:(NSInteger)s { return s == 2 ? Load(@"friends").count : 1; }
- (void)tableView:(UITableView *)t willDisplayCell:(UITableViewCell *)c forRowAtIndexPath:(NSIndexPath *)ip { c.backgroundColor = [UIColor colorWithWhite:1 alpha:0.93]; }
- (UITableViewCell *)tableView:(UITableView *)t cellForRowAtIndexPath:(NSIndexPath *)ip {
    UITableViewCell *c = [t dequeueReusableCellWithIdentifier:@"s"] ?: [[UITableViewCell alloc] initWithStyle:UITableViewCellStyleDefault reuseIdentifier:@"s"];
    if (ip.section == 0) c.textLabel.text = [[NSUserDefaults standardUserDefaults] stringForKey:@"name"] ?: @"Tap to set";
    else if (ip.section == 1) c.textLabel.text = [NSString stringWithFormat:@"%ld seconds", (long)Seconds()];
    else c.textLabel.text = Load(@"friends")[ip.row];
    return c;
}
- (void)ask:(NSString *)title tag:(NSInteger)tag {
    UIAlertView *a = [[UIAlertView alloc] initWithTitle:title message:nil delegate:self cancelButtonTitle:@"Cancel" otherButtonTitles:@"Save", nil];
    a.alertViewStyle = UIAlertViewStylePlainTextInput; a.tag = tag; [a show];
}
- (void)add { [self ask:@"Add friend" tag:2]; }
- (void)tableView:(UITableView *)t didSelectRowAtIndexPath:(NSIndexPath *)ip {
    [t deselectRowAtIndexPath:ip animated:YES];
    if (ip.section == 0) [self ask:@"Username" tag:0];
    if (ip.section == 1) { Save(@"secs", @(Seconds() % 10 + 1)); [t reloadData]; }
}
- (void)alertView:(UIAlertView *)a clickedButtonAtIndex:(NSInteger)i {
    NSString *text = [a textFieldAtIndex:0].text;
    if (i == a.cancelButtonIndex || !text.length) return;
    if (a.tag == 0) Save(@"name", text); else Save(@"friends", [Load(@"friends") arrayByAddingObject:text]);
    [self.tableView reloadData];
}
@end

// ---- Snap Action archive feed ----
@implementation FeedVC
- (id)initWithStyle:(UITableViewStyle)s {
    if ((self = [super initWithStyle:s])) self.title = @"Posts";
    return self;
}
- (void)viewDidLoad {
    [super viewDidLoad];
    UIView *bg = [UIView new]; bg.backgroundColor = [Theme backdrop]; self.tableView.backgroundView = bg;
    UIView *banner = [[UIView alloc] initWithFrame:CGRectMake(0, 0, 320, 78)];
    banner.backgroundColor = [Theme candy];
    UILabel *headline = [[UILabel alloc] initWithFrame:CGRectMake(12, 8, 296, 25)];
    headline.text = @"Your archive, your way"; headline.font = [UIFont boldSystemFontOfSize:18]; headline.textColor = [UIColor blackColor]; headline.backgroundColor = [UIColor clearColor];
    UILabel *sub = [[UILabel alloc] initWithFrame:CGRectMake(12, 33, 296, 38)];
    sub.text = @"Connect Bluesky from Accounts to prepare your social export."; sub.font = [UIFont systemFontOfSize:12]; sub.textColor = [UIColor blackColor]; sub.numberOfLines = 2; sub.backgroundColor = [UIColor clearColor];
    [banner addSubview:headline]; [banner addSubview:sub]; self.tableView.tableHeaderView = banner;
    self.tableView.rowHeight = 64;
    self.navigationItem.rightBarButtonItem = [[UIBarButtonItem alloc] initWithBarButtonSystemItem:UIBarButtonSystemItemAdd target:self action:@selector(compose)];
    [[NSNotificationCenter defaultCenter] addObserver:self.tableView selector:@selector(reloadData) name:@"snapPostsChanged" object:nil];
}
- (NSArray *)posts { return [[NSUserDefaults standardUserDefaults] arrayForKey:@"snapPosts"] ?: @[]; }
- (NSInteger)tableView:(UITableView *)t numberOfRowsInSection:(NSInteger)s { return [self posts].count; }
- (UITableViewCell *)tableView:(UITableView *)t cellForRowAtIndexPath:(NSIndexPath *)ip {
    UITableViewCell *c = [t dequeueReusableCellWithIdentifier:@"post"] ?: [[UITableViewCell alloc] initWithStyle:UITableViewCellStyleSubtitle reuseIdentifier:@"post"];
    NSDictionary *p = [self posts][ip.row];
    c.textLabel.text = p[@"text"];
    c.textLabel.numberOfLines = 2; c.textLabel.font = [UIFont systemFontOfSize:14];
    c.detailTextLabel.text = p[@"date"];
    c.backgroundColor = [UIColor colorWithWhite:1 alpha:0.94];
    return c;
}
- (void)compose {
    UIAlertView *a = [[UIAlertView alloc] initWithTitle:@"New post" message:@"Add a note to your local Snap Action archive." delegate:self cancelButtonTitle:@"Cancel" otherButtonTitles:@"Post", nil];
    a.alertViewStyle = UIAlertViewStylePlainTextInput; a.tag = 41; [a show];
}
- (void)alertView:(UIAlertView *)a clickedButtonAtIndex:(NSInteger)i {
    if (a.tag != 41 || i != 1) return;
    NSString *value = [[a textFieldAtIndex:0].text stringByTrimmingCharactersInSet:[NSCharacterSet whitespaceAndNewlineCharacterSet]];
    if (!value.length) return;
    NSMutableArray *items = [[self posts] mutableCopy];
    NSDateFormatter *f = [NSDateFormatter new]; [f setDateStyle:NSDateFormatterMediumStyle]; [f setTimeStyle:NSDateFormatterShortStyle];
    [items insertObject:@{@"text":value, @"date":[f stringFromDate:[NSDate date]]} atIndex:0];
    [[NSUserDefaults standardUserDefaults] setObject:items forKey:@"snapPosts"];
    [[NSUserDefaults standardUserDefaults] synchronize]; [self.tableView reloadData];
}
@end

// ---- Account connections and export ----
@implementation AccountsVC
- (id)initWithStyle:(UITableViewStyle)s { if ((self = [super initWithStyle:s])) self.title = @"Accounts"; return self; }
- (void)viewDidLoad {
    [super viewDidLoad];
    UIView *bg = [UIView new]; bg.backgroundColor = [Theme backdrop]; self.tableView.backgroundView = bg;
    [[NSNotificationCenter defaultCenter] addObserver:self.tableView selector:@selector(reloadData) name:@"bskyChanged" object:nil];
}
- (NSInteger)numberOfSectionsInTableView:(UITableView *)t { return 2; }
- (NSInteger)tableView:(UITableView *)t numberOfRowsInSection:(NSInteger)s { return s == 0 && [[Bluesky shared] handle] ? 2 : 1; }
- (UIView *)tableView:(UITableView *)t viewForHeaderInSection:(NSInteger)s {
    UILabel *l = [UILabel new]; l.text = s == 0 ? @"  Bluesky" : @"  Your data export";
    l.backgroundColor = [UIColor blackColor]; l.textColor = [UIColor whiteColor]; l.font = [UIFont boldSystemFontOfSize:15];
    return l;
}
- (CGFloat)tableView:(UITableView *)t heightForHeaderInSection:(NSInteger)s { return 28; }
- (UITableViewCell *)tableView:(UITableView *)t cellForRowAtIndexPath:(NSIndexPath *)ip {
    UITableViewCell *c = [[UITableViewCell alloc] initWithStyle:UITableViewCellStyleDefault reuseIdentifier:nil];
    NSString *h = [[Bluesky shared] handle];
    if (ip.section == 1) c.textLabel.text = @"Export my posts";
    else if (ip.row == 1) c.textLabel.text = @"Refresh my posts";
    else c.textLabel.text = h ? [@"Sign out @" stringByAppendingString:h] : @"Sign in to Bluesky";
    return c;
}
- (void)tableView:(UITableView *)t didSelectRowAtIndexPath:(NSIndexPath *)ip {
    [t deselectRowAtIndexPath:ip animated:YES];
    if (ip.section == 1) [self exportPosts];
    else if (ip.row == 1) [[Bluesky shared] importPosts];
    else if ([[Bluesky shared] handle]) [[Bluesky shared] signOut];
    else [[Bluesky shared] signIn];
}
- (void)exportPosts {
    NSArray *posts = [[NSUserDefaults standardUserDefaults] arrayForKey:@"snapPosts"] ?: @[];
    NSDictionary *archive = @{@"format":@"Snap Action local archive", @"version":@1, @"posts":posts};
    NSError *error = nil; NSData *data = [NSJSONSerialization dataWithJSONObject:archive options:NSJSONWritingPrettyPrinted error:&error];
    if (!data || error) { [[[UIAlertView alloc] initWithTitle:@"Export unavailable" message:@"The local archive could not be prepared." delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show]; return; }
    NSString *path = [NSTemporaryDirectory() stringByAppendingPathComponent:@"SnapAction-Posts.json"];
    if (![data writeToFile:path atomically:YES]) { [[[UIAlertView alloc] initWithTitle:@"Export unavailable" message:@"Could not write the export file." delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show]; return; }
    if (NSClassFromString(@"UIActivityViewController")) {   // iOS 6 and later
        UIActivityViewController *share = [[UIActivityViewController alloc] initWithActivityItems:@[[NSURL fileURLWithPath:path]] applicationActivities:nil];
        [self presentViewController:share animated:YES completion:nil];
    } else {
        [UIPasteboard generalPasteboard].string = [[NSString alloc] initWithData:data encoding:NSUTF8StringEncoding];
        [[[UIAlertView alloc] initWithTitle:@"Export" message:@"Copied to the clipboard." delegate:nil cancelButtonTitle:@"OK" otherButtonTitles:nil] show];
    }
}
@end
