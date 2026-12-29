ARCHS = armv7
TARGET = iphone:clang:9.3:5.0
GO_EASY_ON_ME = 1
include $(THEOS)/makefiles/common.mk
APPLICATION_NAME = SnapAction
SnapAction_FILES = $(wildcard SnapAction/*.m)
SnapAction_CFLAGS = -fobjc-arc -Wno-deprecated-declarations
SnapAction_FRAMEWORKS = UIKit CoreGraphics QuartzCore Security
SnapAction_CODESIGN_FLAGS = -Sent.plist
SnapAction_LDFLAGS = -fno-objc-arc -Wl,-ld_classic
include $(THEOS_MAKE_PATH)/application.mk
