# Unity RPG Learning

基于 Unity 6（`6000.7.1f1`）从零开发的 2D RPG 游戏学习项目与进度记录。

本项目跟随 Alex Dev 的 Udemy 课程 **《The Ultimate Guide to Creating an RPG Game in Unity 6》** 逐步实现，用于记录学习过程、练习 C# 与 Unity 游戏开发架构。

## 课程参考

- **原课程**：[The Ultimate Guide to Creating an RPG Game in Unity 6 (Udemy)](https://www.udemy.com/course/2d-rpg-alexdev/)
- **新版教程（B 站）**：[从0编程制作类银河恶魔城游戏 in Unity6 (BV1Zs3gzKEDP)](https://www.bilibili.com/video/BV1Zs3gzKEDP/)
- **旧版教程参考**：[Bilibili (BV1cM4y1p7RF)](https://www.bilibili.com/video/BV1cM4y1p7RF/)

## 开发环境

- **Engine**：Unity `6000.7.1f1`（URP 2D）
- **IDE**：Visual Studio Code（`Unity` + `C# Dev Kit`）
- **SDK**：.NET 10 LTS

## 课程路线与学习进度

- [x] 环境搭建（Unity 6 + VS Code + Git 版本控制）
- [x] 速成部分完结（角色移动/跳跃/攻击、动画事件、受击冷却示例、`Enemy` 继承多态练习，已归档为 Tag [`v0.1-crash-course`](https://github.com/youarer1ght/unity-rpg-learning/tree/v0.1-crash-course)）
- [x] 有限状态机（FSM）与多功能玩家控制器（初始部分完成：Idle / Move / Jump / Fall / WallSlide / WallJump / Dash / 三段 BasicAttack / JumpAttack 状态与动画、Animator 状态机、新版 Input System）
- [ ] 关卡搭建、视差背景（Parallax）与相机控制（进行中：已完成 `Environment Palette` 瓦片调色板基础拼接、多层背景与 Sorting Layer 设置）
- [ ] 敌人 AI 与战斗系统（冲刺、反击、技能）
- [ ] 进阶 RPG 系统（物品、制作、暴击 / 闪避 / 魔法伤害 / 元素效果等属性）
- [ ] UI 界面与存档系统（进度、检查点、物品、技能、经验与货币）
- [ ] 视觉特效、粒子打磨与游戏打包发布

## 日常提交约定

每完成一个小节或功能点提交一次：

```bash
git add .
git commit -m "feat: 实现角色基础移动"
git push
```
