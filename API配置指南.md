# API 配置指南

本指南将帮助您获取 DeepSeek AI 和百度 OCR 的 API 密钥，无需任何编程知识。

---

## 一、DeepSeek API 配置

DeepSeek 是一个强大的 AI 对话模型，用于分析法律案例。

### 1.1 注册 DeepSeek 账号

1. **访问注册页面**  
   打开浏览器，访问：https://platform.deepseek.com/sign_up

2. **填写注册信息**
   - 输入您的电子邮箱地址
   - 设置登录密码（建议使用强密码）
   - 点击"获取验证码"，查收邮箱中的验证码
   - 输入验证码后点击"注册"

3. **验证邮箱**
   - 注册后会收到验证邮件
   - 点击邮件中的链接完成邮箱验证

### 1.2 充值账户

DeepSeek 采用按量付费模式，使用前需要充值。

1. **登录控制台**  
   访问：https://platform.deepseek.com/usage

2. **充值账户**
   - 点击页面右上角的"充值"按钮
   - 选择充值金额（建议首次充值 50-100 元）
   - 支持支付宝、微信支付
   - 完成支付后，余额会立即到账

> **💡 费用说明**：DeepSeek 非常便宜，1 元可以处理约 100 万字符。分析一个案例大约花费 0.01-0.1 元。

### 1.3 创建 API Key

1. **进入 API Keys 页面**  
   访问：https://platform.deepseek.com/api_keys

2. **创建新密钥**
   - 点击"创建 API Key"按钮
   - 为密钥设置一个名称（如"法律助手"）
   - 点击"确定"创建

3. **复制密钥**
   - 密钥创建后会显示一串以 `sk-` 开头的字符串
   - **立即复制并保存！** 密钥只显示一次，关闭后将无法再次查看
   - 建议保存到记事本或密码管理器中

4. **填入软件**
   - 打开 LegalCaseAnalyzer 软件
   - 在"模型配置"区域找到"DeepSeek API Key"
   - 粘贴刚才复制的密钥
   - 点击"测试连接"验证是否配置成功

> **⚠️ 安全提示**：API Key 相当于您的账户密码，请勿泄露给他人！

---

## 二、百度 OCR API 配置（可选）

百度 OCR 用于识别扫描版 PDF 和图片中的文字。如果您只处理文本版 PDF 和 Word 文档，可以跳过此步骤。

### 2.1 注册百度智能云账号

1. **访问注册页面**  
   打开浏览器，访问：https://login.bce.baidu.com/new-reg

2. **注册账号**
   - 输入手机号码
   - 获取并输入短信验证码
   - 设置登录密码
   - 勾选同意服务协议
   - 点击"注册"

3. **实名认证**
   - 注册后会提示进行实名认证
   - 选择"个人认证"
   - 输入姓名和身份证号
   - 进行人脸识别验证
   - 认证通常在 1-2 分钟内完成

### 2.2 创建 OCR 应用

1. **进入 OCR 控制台**  
   访问：https://console.bce.baidu.com/ai/#/ai/ocr/overview/index

2. **创建应用**
   - 点击左侧菜单"应用列表"
   - 点击"创建应用"按钮
   - 填写应用信息：
     - 应用名称：输入"法律文档识别"（或其他名称）
     - 应用类型：选择"其他"
     - 接口选择：勾选"通用文字识别"
     - 文字识别包类型：选择"通用场景文字识别"
   - 点击"立即创建"

3. **获取密钥**
   - 创建成功后，在应用列表中找到刚创建的应用
   - 查看该应用的详细信息
   - 记录两个重要信息：
     - **API Key**：一串字符
     - **Secret Key**：另一串字符
   - 复制这两个密钥并保存

### 2.3 领取免费额度

百度 OCR 提供免费额度，足够日常使用。

1. **领取免费资源**  
   访问：https://console.bce.baidu.com/ai/#/ai/ocr/overview/resource/getFree

2. **选择产品**
   - 找到"通用文字识别（高精度版）"
   - 点击"领取免费资源"
   - 免费额度：每月 1000 次调用
   - 有效期：通常为 6 个月

3. **查看额度**  
   访问：https://console.bce.baidu.com/ai/#/ai/ocr/overview/resource/package
   - 可以看到剩余的免费调用次数

### 2.4 填入软件

1. **打开软件配置**
   - 打开 LegalCaseAnalyzer 软件
   - 在"OCR 配置"区域

2. **启用 OCR**
   - 勾选"启用 OCR 识别"

3. **填写密钥**
   - 在"百度 OCR API Key"框中，粘贴刚才复制的 API Key
   - 在"百度 OCR Secret Key"框中，粘贴 Secret Key

4. **测试连接**
   - 点击"测试 OCR 连接"按钮
   - 如果显示"OCR 连接测试成功"，说明配置正确

> **💡 费用说明**：免费额度用完后，超出部分按次计费。高精度识别：0.008 元/次。

---

## 三、常见问题

### Q1: DeepSeek 注册时收不到验证码怎么办？
**答**：
- 检查邮箱的垃圾邮件文件夹
- 尝试使用 Gmail、QQ 邮箱等常用邮箱
- 等待 5-10 分钟后重试

### Q2: API Key 显示"无效"或"连接失败"？
**答**：
- 检查是否完整复制了整个密钥（包括 `sk-` 前缀）
- 确认 DeepSeek 账户已充值
- 检查网络连接是否正常
- 确认密钥没有被删除或禁用

### Q3: 百度 OCR 提示"认证失败"？
**答**：
- 检查 API Key 和 Secret Key 是否填写正确
- 确认百度智能云账号已完成实名认证
- 确认已创建 OCR 应用并领取免费额度

### Q4: OCR 识别不准确怎么办？
**答**：
- 确保上传的图片或 PDF 清晰度足够
- 避免图片模糊、倾斜或光线不足
- 对于复杂布局，建议先手动调整文档方向

### Q5: DeepSeek 余额用完了怎么办？
**答**：
- 访问 https://platform.deepseek.com/usage
- 点击"充值"按钮继续充值
- 可以随时查看用量和余额

### Q6: 百度 OCR 免费额度用完了怎么办？
**答**：
- 免费额度每月自动刷新
- 也可以在控制台购买资源包（更优惠）
- 或按次付费（0.008 元/次）

### Q7: 如何查看 API 使用量？
**答**：
- **DeepSeek**：https://platform.deepseek.com/usage
- **百度 OCR**：https://console.bce.baidu.com/ai/#/ai/ocr/overview/resource/package

---

## 四、安全建议

1. **保护好您的 API 密钥**
   - 不要分享给他人
   - 不要上传到公开网站
   - 定期更换密钥

2. **监控使用量**
   - 定期检查账户余额和使用情况
   - 发现异常及时更换密钥

3. **备份密钥**
   - 将密钥保存在安全的地方
   - 如果丢失可以在控制台重新生成

---

## 五、技术支持

### DeepSeek 官方支持
- 官方网站：https://www.deepseek.com
- 文档中心：https://platform.deepseek.com/api-docs
- 联系邮箱：support@deepseek.com

### 百度 OCR 官方支持
- 官方文档：https://cloud.baidu.com/doc/OCR/index.html
- 技术论坛：https://ai.baidu.com/forum
- 工单系统：百度智能云控制台 → 工单与支持

### 软件使用帮助
- GitHub 仓库：https://github.com/lidajingtian-cyber/LegalCaseAnalyzer
- 提交问题：https://github.com/lidajingtian-cyber/LegalCaseAnalyzer/issues

---

**配置完成后，您就可以开始使用 LegalCaseAnalyzer 分析法律案例了！** 🎉
