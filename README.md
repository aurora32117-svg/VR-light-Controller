# 室内 VR 交互

Unity 室内场景交互项目。工程中的 C# 组件把 XR 选择和悬停事件转换为灯光、动画及文字反馈。鼠标左键抓取，按G键灯光与门交互

演示视频：


https://github.com/user-attachments/assets/3d788e98-e73f-40df-9eb8-0e1f3f12c584





## 核心交互与关键代码

操作 | 脚本行为 | 实现入口 |
| --- | --- | --- |
| 选中灯具 | 切换 Light.enabled；若已配置灯罩渲染器，通过 MaterialPropertyBlock 同步自发光颜色。 | [ToggleLight.cs](https://github.com/aurora32117-svg/VR-light-Controller/blob/main/Assets/Scripts/ToggleLight.cs) |
| 选中门 | 翻转开门状态并更新 Animator 的 IsOpen 参数，可显示开关提示。 | [DoorToggle.cs](https://github.com/aurora32117-svg/VR-light-Controller/blob/main/Assets/Scripts/DoorToggle.cs) |
| 指向物体 | 按可配置倍数放大，离开后恢复原始尺寸。 | [GrabHoverScale.cs](https://github.com/aurora32117-svg/VR-light-Controller/blob/main/Assets/Scripts/GrabHoverScale.cs) |
连续触发提示 | 新提示会取消上一次计时，避免旧计时器提前清除当前文字。 | [UIManager.cs](https://github.com/aurora32117-svg/VR-light-Controller/blob/main/Assets/Scripts/UIManager.cs)
## 开发环境与运行

Unity 2022.3.62f3 · C# · XR Interaction Toolkit 2.6.5 · OpenXR Plugin 1.14.3 · TextMeshPro 3.0.7。

用 Unity Hub 打开包含 Assets、Packages 和 ProjectSettings 的工程根目录，等待依赖恢复。当前提交的 Build Settings 场景列表为空。复现完整演示需要确认录制时使用的场景及事件绑定。上述行为已核对脚本，头显运行情况待验证。


