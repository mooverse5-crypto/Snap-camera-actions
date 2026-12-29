#import <UIKit/UIKit.h>
@interface Bluesky : NSObject <UIAlertViewDelegate>
+ (Bluesky *)shared;
- (NSString *)handle;   // nil when signed out
- (void)signIn;
- (void)signOut;
- (void)importPosts;
@end
