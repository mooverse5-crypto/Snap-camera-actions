#import <UIKit/UIKit.h>
@interface InboxVC : UITableViewController
@end
@interface CameraVC : UIViewController <UIImagePickerControllerDelegate, UINavigationControllerDelegate, UIActionSheetDelegate>
@end
@interface MeVC : UITableViewController <UIAlertViewDelegate>
@end
@interface FeedVC : UITableViewController <UIAlertViewDelegate>
@end
@interface AccountsVC : UITableViewController <UIAlertViewDelegate>
@end
