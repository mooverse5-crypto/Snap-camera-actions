#import "Theme.h"
#define RGB(r,g,b) [UIColor colorWithRed:r/255.0 green:g/255.0 blue:b/255.0 alpha:1]
@implementation Theme
+ (UIColor *)candy { return RGB(0,200,240); }
+ (UIImage *)stripes:(UIColor *)a with:(UIColor *)b height:(CGFloat)h edge:(UIColor *)edge {
    UIGraphicsBeginImageContextWithOptions(CGSizeMake(24, h), YES, 0);
    [a setFill]; UIRectFill(CGRectMake(0, 0, 24, h));
    [b setFill];
    for (CGFloat y = 0; y < h; y += 24) {
        UIBezierPath *p = [UIBezierPath bezierPath];
        [p moveToPoint:CGPointMake(0, y)];
        [p addLineToPoint:CGPointMake(12, y)];
        [p addLineToPoint:CGPointMake(0, y+12)];
        [p closePath];
        [p moveToPoint:CGPointMake(24, y)];
        [p addLineToPoint:CGPointMake(24, y+12)];
        [p addLineToPoint:CGPointMake(12, y+24)];
        [p addLineToPoint:CGPointMake(0, y+24)];
        [p closePath];
        [p fill];
    }
    if (h > 24) [[UIColor colorWithWhite:1 alpha:0.18] setFill]; else [[UIColor clearColor] setFill];   // iOS 6 gloss
    UIRectFillUsingBlendMode(CGRectMake(0, 0, 24, h/2), kCGBlendModeNormal);
    if (edge) { [edge setFill]; UIRectFill(CGRectMake(0, h-3, 24, 3)); }
    UIImage *img = UIGraphicsGetImageFromCurrentImageContext();
    UIGraphicsEndImageContext();
    return [img resizableImageWithCapInsets:UIEdgeInsetsZero];
}
+ (UIColor *)backdrop {
    return [UIColor colorWithPatternImage:[self stripes:[UIColor blackColor] with:[self candy] height:24 edge:nil]];
}
+ (void)apply {
    [[UINavigationBar appearance] setBackgroundImage:[self stripes:[self candy] with:RGB(0,165,205) height:([[[UIDevice currentDevice] systemVersion] floatValue] >= 7 ? 64 : 44) edge:[UIColor blackColor]] forBarMetrics:UIBarMetricsDefault];
    [[UINavigationBar appearance] setTitleTextAttributes:@{UITextAttributeTextColor: [UIColor blackColor],
        UITextAttributeTextShadowColor: [UIColor whiteColor],
        UITextAttributeTextShadowOffset: [NSValue valueWithUIOffset:UIOffsetMake(0, 1)]}];
    [[UIBarButtonItem appearance] setTintColor:[UIColor blackColor]];
    [[UITabBar appearance] setBackgroundImage:[self stripes:[UIColor blackColor] with:RGB(34,34,34) height:49 edge:nil]];
    [[UITabBar appearance] setSelectedImageTintColor:[self candy]];
}
@end
