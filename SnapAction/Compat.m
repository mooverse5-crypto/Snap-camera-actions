#import <Foundation/Foundation.h>
#import <objc/runtime.h>
// iOS 5 lacks the methods behind array[i] and dict[key].
// class_addMethod leaves newer systems' own versions alone.
static id atIdx(id self, SEL c, NSUInteger i) { return [self objectAtIndex:i]; }
static id forKey(id self, SEL c, id k) { return [self objectForKey:k]; }
static void setIdx(id self, SEL c, id o, NSUInteger i) {
    if (i == [self count]) [self addObject:o]; else [self replaceObjectAtIndex:i withObject:o];
}
static void setKey(id self, SEL c, id o, id k) {
    if (o) [self setObject:o forKey:k]; else [self removeObjectForKey:k];
}
__attribute__((constructor)) static void SACompat(void) {
    class_addMethod([NSArray class], @selector(objectAtIndexedSubscript:), (IMP)atIdx, "@@:I");
    class_addMethod([NSDictionary class], @selector(objectForKeyedSubscript:), (IMP)forKey, "@@:@");
    class_addMethod([NSMutableArray class], @selector(setObject:atIndexedSubscript:), (IMP)setIdx, "v@:@I");
    class_addMethod([NSMutableDictionary class], @selector(setObject:forKeyedSubscript:), (IMP)setKey, "v@:@@");
}
