#import <UIKit/UIKit.h>
#import "Screens.h"
#import "Theme.h"
@interface AppDelegate : UIResponder <UIApplicationDelegate>
@property (strong, nonatomic) UIWindow *window;
@end
@implementation AppDelegate
- (BOOL)application:(UIApplication *)app didFinishLaunchingWithOptions:(NSDictionary *)o {
    [Theme apply];
    NSMutableArray *navs = [NSMutableArray array];
    NSArray *screens = @[[[FeedVC alloc] initWithStyle:UITableViewStylePlain],
                         [[InboxVC alloc] initWithStyle:UITableViewStylePlain],
                         [CameraVC new],
                         [[AccountsVC alloc] initWithStyle:UITableViewStyleGrouped],
                         [[MeVC alloc] initWithStyle:UITableViewStyleGrouped]];
    NSArray *titles = @[@"Posts", @"Inbox", @"Camera", @"Accounts", @"Me"];
    for (NSUInteger i = 0; i < screens.count; i++) {
        UIViewController *v = screens[i];
        v.tabBarItem.title = titles[i];
        [navs addObject:[[UINavigationController alloc] initWithRootViewController:v]];
    }
    UITabBarController *tabs = [UITabBarController new];
    tabs.viewControllers = navs;
    tabs.selectedIndex = 2;
    self.window = [[UIWindow alloc] initWithFrame:[UIScreen mainScreen].bounds];
    self.window.rootViewController = tabs;
    [self.window makeKeyAndVisible];
    return YES;
}
@end
int main(int argc, char *argv[]) {
    @autoreleasepool { return UIApplicationMain(argc, argv, nil, @"AppDelegate"); }
}
