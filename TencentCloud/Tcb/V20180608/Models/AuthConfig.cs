/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class AuthConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>启用自定义OAuth Provider</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomOauthEnabled")]
        public bool? CustomOauthEnabled{ get; set; }

        /// <summary>
        /// <p>关闭注册</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableSignup")]
        public bool? DisableSignup{ get; set; }

        /// <summary>
        /// <p>允许匿名用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAnonymousUsersEnabled")]
        public bool? ExternalAnonymousUsersEnabled{ get; set; }

        /// <summary>
        /// <p>Apple 附加client id。<br>在主 Client ID 之外，追加该 provider 可接受的其他 Client ID，用于 id_token 的 aud 校验白名单。仅 grant_type=id_token 登录（原生 SDK 登录）；授权码流程只用主 Client ID。<br>使用场景：<br>Apple 的 Web 登录用 Services ID，iOS/macOS 原生「Sign in with Apple」用 App Bundle ID，两者 ID 不同，都需被接受。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAppleAdditionalClientIds")]
        public string ExternalAppleAdditionalClientIds{ get; set; }

        /// <summary>
        /// <p>apple OAuth client id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAppleClientId")]
        public string ExternalAppleClientId{ get; set; }

        /// <summary>
        /// <p>apple 启用开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAppleEnabled")]
        public bool? ExternalAppleEnabled{ get; set; }

        /// <summary>
        /// <p>apple OAuth client secret(敏感)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAppleSecret")]
        public string ExternalAppleSecret{ get; set; }

        /// <summary>
        /// <p>启用邮箱登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalEmailEnabled")]
        public bool? ExternalEmailEnabled{ get; set; }

        /// <summary>
        /// <p>启用邮箱MagicLink</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalEmailMagicLinkEnabled")]
        public bool? ExternalEmailMagicLinkEnabled{ get; set; }

        /// <summary>
        /// <p>github OAuth client id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGithubClientId")]
        public string ExternalGithubClientId{ get; set; }

        /// <summary>
        /// <p>github 启用开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGithubEnabled")]
        public bool? ExternalGithubEnabled{ get; set; }

        /// <summary>
        /// <p>github OAuth client secret(敏感)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGithubSecret")]
        public string ExternalGithubSecret{ get; set; }

        /// <summary>
        /// <p>启用手机号登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalPhoneEnabled")]
        public bool? ExternalPhoneEnabled{ get; set; }

        /// <summary>
        /// <p>OAuth默认回调URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalRedirectUrl")]
        public string ExternalRedirectUrl{ get; set; }

        /// <summary>
        /// <p>JWT过期时间(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JwtExp")]
        public long? JwtExp{ get; set; }

        /// <summary>
        /// <p>允许未验证邮箱登录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerAllowUnverifiedEmailSignIns")]
        public bool? MailerAllowUnverifiedEmailSignIns{ get; set; }

        /// <summary>
        /// <p>免邮箱验证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerAUTOCONFIRM")]
        public bool? MailerAUTOCONFIRM{ get; set; }

        /// <summary>
        /// <p>邮件OTP过期(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerOtpExp")]
        public long? MailerOtpExp{ get; set; }

        /// <summary>
        /// <p>邮件OTP长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerOtpLength")]
        public long? MailerOtpLength{ get; set; }

        /// <summary>
        /// <p>安全邮箱变更</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSecureEmailChangeEnabled")]
        public bool? MailerSecureEmailChangeEnabled{ get; set; }

        /// <summary>
        /// <p>确认邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsConfirmation")]
        public string MailerSubjectsConfirmation{ get; set; }

        /// <summary>
        /// <p>邮箱变更邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsEmailChange")]
        public string MailerSubjectsEmailChange{ get; set; }

        /// <summary>
        /// <p>邀请邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsInvite")]
        public string MailerSubjectsInvite{ get; set; }

        /// <summary>
        /// <p>魔法链接邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsMagicLink")]
        public string MailerSubjectsMagicLink{ get; set; }

        /// <summary>
        /// <p>重认证邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsREAUTHENTICATION")]
        public string MailerSubjectsREAUTHENTICATION{ get; set; }

        /// <summary>
        /// <p>密码恢复邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsRecovery")]
        public string MailerSubjectsRecovery{ get; set; }

        /// <summary>
        /// <p>密码已变更通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsPasswordChangedNotification")]
        public string MailerSubjectsPasswordChangedNotification{ get; set; }

        /// <summary>
        /// <p>邮箱已变更通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsEmailChangedNotification")]
        public string MailerSubjectsEmailChangedNotification{ get; set; }

        /// <summary>
        /// <p>手机号已变更通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsPhoneChangedNotification")]
        public string MailerSubjectsPhoneChangedNotification{ get; set; }

        /// <summary>
        /// <p>身份已绑定通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsIdentityLinkedNotification")]
        public string MailerSubjectsIdentityLinkedNotification{ get; set; }

        /// <summary>
        /// <p>身份已解绑通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsIdentityUnLinkedNotification")]
        public string MailerSubjectsIdentityUnLinkedNotification{ get; set; }

        /// <summary>
        /// <p>MFA因子已绑定通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsMfaFactorEnrolledNotification")]
        public string MailerSubjectsMfaFactorEnrolledNotification{ get; set; }

        /// <summary>
        /// <p>MFA因子已解绑通知邮件主题</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerSubjectsMfaFactorUnEnrolledNotification")]
        public string MailerSubjectsMfaFactorUnEnrolledNotification{ get; set; }

        /// <summary>
        /// <p>确认邮件模板正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_CONFIRMATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesConfirmationContent")]
        public string MailerTemplatesConfirmationContent{ get; set; }

        /// <summary>
        /// <p>邮箱变更邮件模板正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_EMAIL_CHANGE_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesEmailChangeContent")]
        public string MailerTemplatesEmailChangeContent{ get; set; }

        /// <summary>
        /// <p>邀请邮件模板正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_INVITE_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesInviteContent")]
        public string MailerTemplatesInviteContent{ get; set; }

        /// <summary>
        /// <p>魔法链接邮件模板正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_MAGIC_LINK_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesMagicLinkContent")]
        public string MailerTemplatesMagicLinkContent{ get; set; }

        /// <summary>
        /// <p>重认证邮件模板正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_REAUTHENTICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesREAUTHENTICATIONContent")]
        public string MailerTemplatesREAUTHENTICATIONContent{ get; set; }

        /// <summary>
        /// <p>密码恢复邮件模板正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_RECOVERY_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesRecoveryContent")]
        public string MailerTemplatesRecoveryContent{ get; set; }

        /// <summary>
        /// <p>密码已变更通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_PASSWORD_CHANGED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesPasswordChangedNotificationContent")]
        public string MailerTemplatesPasswordChangedNotificationContent{ get; set; }

        /// <summary>
        /// <p>邮箱已变更通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_EMAIL_CHANGED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesEmailChangedNotificationContent")]
        public string MailerTemplatesEmailChangedNotificationContent{ get; set; }

        /// <summary>
        /// <p>手机号已变更通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_PHONE_CHANGED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesPhoneChangedNotificationContent")]
        public string MailerTemplatesPhoneChangedNotificationContent{ get; set; }

        /// <summary>
        /// <p>身份已绑定通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_IDENTITY_LINKED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesIdentityLinkedNotificationContent")]
        public string MailerTemplatesIdentityLinkedNotificationContent{ get; set; }

        /// <summary>
        /// <p>身份已解绑通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_IDENTITY_UNLINKED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesIdentityUnLinkedNotificationContent")]
        public string MailerTemplatesIdentityUnLinkedNotificationContent{ get; set; }

        /// <summary>
        /// <p>MFA因子已绑定通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_MFA_FACTOR_ENROLLED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesMfaFactorEnrolledNotificationContent")]
        public string MailerTemplatesMfaFactorEnrolledNotificationContent{ get; set; }

        /// <summary>
        /// <p>MFA因子已解绑通知邮件正文(内联HTML,对齐Supabase Management API的MAILER_TEMPLATES_MFA_FACTOR_UNENROLLED_NOTIFICATION_CONTENT;非空时直接作邮件正文)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerTemplatesMfaFactorUnEnrolledNotificationContent")]
        public string MailerTemplatesMfaFactorUnEnrolledNotificationContent{ get; set; }

        /// <summary>
        /// <p>启用密码已变更通知邮件(对齐Supabase MAILER_NOTIFICATIONS_PASSWORD_CHANGED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsPasswordChangedEnabled")]
        public bool? MailerNotificationsPasswordChangedEnabled{ get; set; }

        /// <summary>
        /// <p>启用邮箱已变更通知邮件(对齐Supabase MAILER_NOTIFICATIONS_EMAIL_CHANGED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsEmailChangedEnabled")]
        public bool? MailerNotificationsEmailChangedEnabled{ get; set; }

        /// <summary>
        /// <p>启用手机号已变更通知邮件(对齐Supabase MAILER_NOTIFICATIONS_PHONE_CHANGED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsPhoneChangedEnabled")]
        public bool? MailerNotificationsPhoneChangedEnabled{ get; set; }

        /// <summary>
        /// <p>启用身份已绑定通知邮件(对齐Supabase MAILER_NOTIFICATIONS_IDENTITY_LINKED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsIdentityLinkedEnabled")]
        public bool? MailerNotificationsIdentityLinkedEnabled{ get; set; }

        /// <summary>
        /// <p>启用身份已解绑通知邮件(对齐Supabase MAILER_NOTIFICATIONS_IDENTITY_UNLINKED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsIdentityUnLinkedEnabled")]
        public bool? MailerNotificationsIdentityUnLinkedEnabled{ get; set; }

        /// <summary>
        /// <p>启用MFA因子已绑定通知邮件(对齐Supabase MAILER_NOTIFICATIONS_MFA_FACTOR_ENROLLED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsMfaFactorEnrolledEnabled")]
        public bool? MailerNotificationsMfaFactorEnrolledEnabled{ get; set; }

        /// <summary>
        /// <p>启用MFA因子已解绑通知邮件(对齐Supabase MAILER_NOTIFICATIONS_MFA_FACTOR_UNENROLLED_ENABLED)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerNotificationsMfaFactorUnEnrolledEnabled")]
        public bool? MailerNotificationsMfaFactorUnEnrolledEnabled{ get; set; }

        /// <summary>
        /// <p>确认邮件回跳URL相对路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerUrlPathsConfirmation")]
        public string MailerUrlPathsConfirmation{ get; set; }

        /// <summary>
        /// <p>邮箱变更邮件回跳URL相对路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerUrlPathsEmailChange")]
        public string MailerUrlPathsEmailChange{ get; set; }

        /// <summary>
        /// <p>邀请邮件回跳URL相对路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerUrlPathsInvite")]
        public string MailerUrlPathsInvite{ get; set; }

        /// <summary>
        /// <p>密码恢复邮件回跳URL相对路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MailerUrlPathsRecovery")]
        public string MailerUrlPathsRecovery{ get; set; }

        /// <summary>
        /// <p>密码最短长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordMinLength")]
        public long? PasswordMinLength{ get; set; }

        /// <summary>
        /// <p>密码必需字符类别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordRequiredCharacters")]
        public string PasswordRequiredCharacters{ get; set; }

        /// <summary>
        /// <p>匿名用户请求上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitAnonymousUsers")]
        public long? RateLimitAnonymousUsers{ get; set; }

        /// <summary>
        /// <p>每小时发信上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitEmailSent")]
        public long? RateLimitEmailSent{ get; set; }

        /// <summary>
        /// <p>每小时OTP上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitOtp")]
        public long? RateLimitOtp{ get; set; }

        /// <summary>
        /// <p>每小时发短信上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitSmsSent")]
        public long? RateLimitSmsSent{ get; set; }

        /// <summary>
        /// <p>5分钟token refresh上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitTokenRefresh")]
        public long? RateLimitTokenRefresh{ get; set; }

        /// <summary>
        /// <p>5分钟verify上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitVerify")]
        public long? RateLimitVerify{ get; set; }

        /// <summary>
        /// <p>允许加密断言</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamlAllowEncryptedAssertions")]
        public bool? SamlAllowEncryptedAssertions{ get; set; }

        /// <summary>
        /// <p>启用SAML</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamlEnabled")]
        public bool? SamlEnabled{ get; set; }

        /// <summary>
        /// <p>SAML对外URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SamlExternalUrl")]
        public string SamlExternalUrl{ get; set; }

        /// <summary>
        /// <p>启用CAPTCHA</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityCaptchaEnabled")]
        public bool? SecurityCaptchaEnabled{ get; set; }

        /// <summary>
        /// <p>CAPTCHA提供商(hcaptcha/turnstile)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityCaptchaProvider")]
        public string SecurityCaptchaProvider{ get; set; }

        /// <summary>
        /// <p>CAPTCHA密钥(敏感)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityCaptchaSecret")]
        public string SecurityCaptchaSecret{ get; set; }

        /// <summary>
        /// <p>允许手动绑定identity</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityManualLinkingEnabled")]
        public bool? SecurityManualLinkingEnabled{ get; set; }

        /// <summary>
        /// <p>refresh token复用窗口(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityRefreshTokenReuseInterval")]
        public long? SecurityRefreshTokenReuseInterval{ get; set; }

        /// <summary>
        /// <p>SecurityUpdatePwdReAuth</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityUpdatePwdReAuth")]
        public bool? SecurityUpdatePwdReAuth{ get; set; }

        /// <summary>
        /// <p>主站URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SiteUrl")]
        public string SiteUrl{ get; set; }

        /// <summary>
        /// <p>是否免短信验证直接确认手机号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsAUTOCONFIRM")]
        public bool? SmsAUTOCONFIRM{ get; set; }

        /// <summary>
        /// <p>同一手机号最短发信间隔(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsMaxFrequency")]
        public long? SmsMaxFrequency{ get; set; }

        /// <summary>
        /// <p>短信OTP过期时间(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsOtpExp")]
        public long? SmsOtpExp{ get; set; }

        /// <summary>
        /// <p>短信OTP长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsOtpLength")]
        public long? SmsOtpLength{ get; set; }

        /// <summary>
        /// <p>短信服务商(twilio/messagebird/textlocal/vonage等)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsProvider")]
        public string SmsProvider{ get; set; }

        /// <summary>
        /// <p>测试用固定OTP(手机号:验证码,多个逗号分隔)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsTestOtp")]
        public string SmsTestOtp{ get; set; }

        /// <summary>
        /// <p>SMTP管理员邮箱</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpAdminEmail")]
        public string SmtpAdminEmail{ get; set; }

        /// <summary>
        /// <p>自定义SMTP头(JSON)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpHeaders")]
        public string SmtpHeaders{ get; set; }

        /// <summary>
        /// <p>SMTP主机</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpHost")]
        public string SmtpHost{ get; set; }

        /// <summary>
        /// <p>SMTP日志</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpLoggingEnabled")]
        public bool? SmtpLoggingEnabled{ get; set; }

        /// <summary>
        /// <p>最短发信间隔(秒)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpMaxFrequency")]
        public long? SmtpMaxFrequency{ get; set; }

        /// <summary>
        /// <p>SMTP密码(敏感)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpPass")]
        public string SmtpPass{ get; set; }

        /// <summary>
        /// <p>SMTP端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpPort")]
        public long? SmtpPort{ get; set; }

        /// <summary>
        /// <p>发件人名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpSenderName")]
        public string SmtpSenderName{ get; set; }

        /// <summary>
        /// <p>SMTP用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmtpUser")]
        public string SmtpUser{ get; set; }

        /// <summary>
        /// <p>重定向白名单(CSV)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UriAllowList")]
        public string UriAllowList{ get; set; }

        /// <summary>
        /// <p>更新时需要输入当前密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityUpdatePwdCurrentPwd")]
        public bool? SecurityUpdatePwdCurrentPwd{ get; set; }

        /// <summary>
        /// <p>允许没有电子邮件地址的用户使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAppleEmailOptional")]
        public bool? ExternalAppleEmailOptional{ get; set; }

        /// <summary>
        /// <p>测试OTP有效期截止时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsTestOtpValidUntil")]
        public string SmsTestOtpValidUntil{ get; set; }

        /// <summary>
        /// <p>BYO短信授权方式(secret_key=自填密钥,默认;assume_role=CAM策略授权,仅腾讯云,发送时按envID取STS临时凭证,无需托管密钥)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOAuthType")]
        public string SmsBYOAuthType{ get; set; }

        /// <summary>
        /// <p>BYO短信 SecretId(阿里云为AccessKey ID;auth_type=secret_key时必填,明文存储可回显)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOSecretId")]
        public string SmsBYOSecretId{ get; set; }

        /// <summary>
        /// <p>BYO短信 SecretKey(阿里云为AccessKey Secret;敏感,加密落库,回读掩码)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOSecretKey")]
        public string SmsBYOSecretKey{ get; set; }

        /// <summary>
        /// <p>BYO短信凭据keyID(凭据管理服务托管密钥的引用,与自填密钥二选一)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOCredentialKeyId")]
        public string SmsBYOCredentialKeyId{ get; set; }

        /// <summary>
        /// <p>腾讯云短信 SDK AppId(仅腾讯云;阿里云无需填写)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOSdkAppId")]
        public string SmsBYOSdkAppId{ get; set; }

        /// <summary>
        /// <p>短信签名(腾讯云/阿里云通用)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOSignName")]
        public string SmsBYOSignName{ get; set; }

        /// <summary>
        /// <p>短信模板ID(阿里云填模板CODE;模板变量固定为${code})</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOTemplateId")]
        public string SmsBYOTemplateId{ get; set; }

        /// <summary>
        /// <p>短信SenderId(可选,仅腾讯云国际/港澳台短信,国内必须为空)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOSenderId")]
        public string SmsBYOSenderId{ get; set; }

        /// <summary>
        /// <p>当短信自定义模板含多个占位符时，平台只负责生成验证码值，其余占位符由调用方在此提供。  无需提供验证码对应的占位的值，验证码由云开发平台侧生成。 如果是命名占位的服务商的短信模板，这里的参数按照需要对应的占位的key和value，会按照对应的key和value在发送短信时，填充到模板中。 如果是序号占位的服务商的短信模板，这里的参数不需要key, 只需要填写对应的value, 会按照填写的顺序依次填充到模板中。</p><p>参数格式：必须是json类型的字符串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOTemplateExtendParam")]
        public string SmsBYOTemplateExtendParam{ get; set; }

        /// <summary>
        /// <p>短信验证码发送通道类型。</p><p>枚举值：</p><ul><li>template： 自定义短信模板配置，需要配置对应的短信服务商使用<br>腾讯云 · 凭据管理服务托管（keyID(云开发平台-扩展功能-授权管理界面获取， 如果不填会默认创建一个key) + ak/sk）<br>&quot;Config&quot;: {<br>  &quot;SmsBYOType&quot;: &quot;template&quot;,<br>  &quot;SmsProvider&quot;: &quot;tencent&quot;,<br>  &quot;SmsBYOAuthType&quot;: &quot;secret_key&quot;,<br>  &quot;SmsBYOSdkAppId&quot;: &quot;1400000000&quot;,<br>  &quot;SmsBYOSignName&quot;: &quot;签名&quot;,<br>  &quot;SmsBYOTemplateId&quot;: &quot;123456&quot;,<br>  &quot;SmsBYOCredentialKeyId&quot;: &quot;smsLoginKey_tencent_cn&quot;,<br>  &quot;SmsBYOSecretId&quot;: &quot;AKID-xxx&quot;,<br>  &quot;SmsBYOSecretKey&quot;: &quot;sk-xxx&quot;<br>}<br>腾讯云 · CAM 策略授权（仅限同一个uin账号下）<br>&quot;Config&quot;: {<br>  &quot;SmsBYOType&quot;: &quot;template&quot;,<br>  &quot;SmsProvider&quot;: &quot;tencent&quot;,<br>  &quot;SmsBYOAuthType&quot;: &quot;assume_role&quot;,<br>  &quot;SmsBYOSdkAppId&quot;: &quot;1400000000&quot;,<br>  &quot;SmsBYOSignName&quot;: &quot;签名&quot;,<br>  &quot;SmsBYOTemplateId&quot;: &quot;123456&quot;<br>}</li><li>function： 使用云函数作为短信发送通道，需配合 CloudFunction 参数使用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOType")]
        public string SmsBYOType{ get; set; }

        /// <summary>
        /// <p>发送验证码的云函数名，当前仅支持 SendVerificationCode。</p><p>函数入参：</p><ul><li>Mobile：字符串（手机号，连续 E.164 格式，如 +8613800000000）</li><li>VerificationCode：字符串（验证码，如 123456）</li></ul><p>函数返回值：</p><ul><li>ErrorCode：int（0 表示成功，非 0 表示失败）</li><li>ErrorMessage：字符串（ErrorCode 非 0 时返回错误信息）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SmsBYOFunctionName")]
        public string SmsBYOFunctionName{ get; set; }

        /// <summary>
        /// <p>Google 登录总开关。默认 false。关闭后 /authorize?provider=google 与 signInWithIdToken（google issuer）均不可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGoogleEnabled")]
        public bool? ExternalGoogleEnabled{ get; set; }

        /// <summary>
        /// <p>Google Cloud Console 创建的 OAuth Client ID（通常是 xxx.apps.googleusercontent.com）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGoogleClientId")]
        public string ExternalGoogleClientId{ get; set; }

        /// <summary>
        /// <p>Google Client Id对应的Client Secret（GOCSPX- 前缀）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGoogleSecret")]
        public string ExternalGoogleSecret{ get; set; }

        /// <summary>
        /// <p>Google附加的Client ID。<br>在主 Client ID 之外，追加该 provider 可接受的其他 Client ID，用于 id_token 的 aud 校验白名单。仅 grant_type=id_token 登录（原生 SDK 登录）；授权码流程只用主 Client ID。<br>使用场景：<br>Web / iOS / Android 在 Google Cloud Console 是三个独立 OAuth Client，client_id 各不相同。原生端用 Google SDK 登录拿到的 id_token，其 aud 是平台自己的 client_id，不是 Web 端的。不配则报 Unacceptable audience in id_token。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGoogleAdditionalClientIds")]
        public string ExternalGoogleAdditionalClientIds{ get; set; }

        /// <summary>
        /// <p>Google跳过 OIDC id_token 的 nonce 校验。默认 false。仅当第三方端自身不回传 nonce 时才开，开启会削弱重放防护，生产不建议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalGoogleSkipNonceCheck")]
        public bool? ExternalGoogleSkipNonceCheck{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CustomOauthEnabled", this.CustomOauthEnabled);
            this.SetParamSimple(map, prefix + "DisableSignup", this.DisableSignup);
            this.SetParamSimple(map, prefix + "ExternalAnonymousUsersEnabled", this.ExternalAnonymousUsersEnabled);
            this.SetParamSimple(map, prefix + "ExternalAppleAdditionalClientIds", this.ExternalAppleAdditionalClientIds);
            this.SetParamSimple(map, prefix + "ExternalAppleClientId", this.ExternalAppleClientId);
            this.SetParamSimple(map, prefix + "ExternalAppleEnabled", this.ExternalAppleEnabled);
            this.SetParamSimple(map, prefix + "ExternalAppleSecret", this.ExternalAppleSecret);
            this.SetParamSimple(map, prefix + "ExternalEmailEnabled", this.ExternalEmailEnabled);
            this.SetParamSimple(map, prefix + "ExternalEmailMagicLinkEnabled", this.ExternalEmailMagicLinkEnabled);
            this.SetParamSimple(map, prefix + "ExternalGithubClientId", this.ExternalGithubClientId);
            this.SetParamSimple(map, prefix + "ExternalGithubEnabled", this.ExternalGithubEnabled);
            this.SetParamSimple(map, prefix + "ExternalGithubSecret", this.ExternalGithubSecret);
            this.SetParamSimple(map, prefix + "ExternalPhoneEnabled", this.ExternalPhoneEnabled);
            this.SetParamSimple(map, prefix + "ExternalRedirectUrl", this.ExternalRedirectUrl);
            this.SetParamSimple(map, prefix + "JwtExp", this.JwtExp);
            this.SetParamSimple(map, prefix + "MailerAllowUnverifiedEmailSignIns", this.MailerAllowUnverifiedEmailSignIns);
            this.SetParamSimple(map, prefix + "MailerAUTOCONFIRM", this.MailerAUTOCONFIRM);
            this.SetParamSimple(map, prefix + "MailerOtpExp", this.MailerOtpExp);
            this.SetParamSimple(map, prefix + "MailerOtpLength", this.MailerOtpLength);
            this.SetParamSimple(map, prefix + "MailerSecureEmailChangeEnabled", this.MailerSecureEmailChangeEnabled);
            this.SetParamSimple(map, prefix + "MailerSubjectsConfirmation", this.MailerSubjectsConfirmation);
            this.SetParamSimple(map, prefix + "MailerSubjectsEmailChange", this.MailerSubjectsEmailChange);
            this.SetParamSimple(map, prefix + "MailerSubjectsInvite", this.MailerSubjectsInvite);
            this.SetParamSimple(map, prefix + "MailerSubjectsMagicLink", this.MailerSubjectsMagicLink);
            this.SetParamSimple(map, prefix + "MailerSubjectsREAUTHENTICATION", this.MailerSubjectsREAUTHENTICATION);
            this.SetParamSimple(map, prefix + "MailerSubjectsRecovery", this.MailerSubjectsRecovery);
            this.SetParamSimple(map, prefix + "MailerSubjectsPasswordChangedNotification", this.MailerSubjectsPasswordChangedNotification);
            this.SetParamSimple(map, prefix + "MailerSubjectsEmailChangedNotification", this.MailerSubjectsEmailChangedNotification);
            this.SetParamSimple(map, prefix + "MailerSubjectsPhoneChangedNotification", this.MailerSubjectsPhoneChangedNotification);
            this.SetParamSimple(map, prefix + "MailerSubjectsIdentityLinkedNotification", this.MailerSubjectsIdentityLinkedNotification);
            this.SetParamSimple(map, prefix + "MailerSubjectsIdentityUnLinkedNotification", this.MailerSubjectsIdentityUnLinkedNotification);
            this.SetParamSimple(map, prefix + "MailerSubjectsMfaFactorEnrolledNotification", this.MailerSubjectsMfaFactorEnrolledNotification);
            this.SetParamSimple(map, prefix + "MailerSubjectsMfaFactorUnEnrolledNotification", this.MailerSubjectsMfaFactorUnEnrolledNotification);
            this.SetParamSimple(map, prefix + "MailerTemplatesConfirmationContent", this.MailerTemplatesConfirmationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesEmailChangeContent", this.MailerTemplatesEmailChangeContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesInviteContent", this.MailerTemplatesInviteContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesMagicLinkContent", this.MailerTemplatesMagicLinkContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesREAUTHENTICATIONContent", this.MailerTemplatesREAUTHENTICATIONContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesRecoveryContent", this.MailerTemplatesRecoveryContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesPasswordChangedNotificationContent", this.MailerTemplatesPasswordChangedNotificationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesEmailChangedNotificationContent", this.MailerTemplatesEmailChangedNotificationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesPhoneChangedNotificationContent", this.MailerTemplatesPhoneChangedNotificationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesIdentityLinkedNotificationContent", this.MailerTemplatesIdentityLinkedNotificationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesIdentityUnLinkedNotificationContent", this.MailerTemplatesIdentityUnLinkedNotificationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesMfaFactorEnrolledNotificationContent", this.MailerTemplatesMfaFactorEnrolledNotificationContent);
            this.SetParamSimple(map, prefix + "MailerTemplatesMfaFactorUnEnrolledNotificationContent", this.MailerTemplatesMfaFactorUnEnrolledNotificationContent);
            this.SetParamSimple(map, prefix + "MailerNotificationsPasswordChangedEnabled", this.MailerNotificationsPasswordChangedEnabled);
            this.SetParamSimple(map, prefix + "MailerNotificationsEmailChangedEnabled", this.MailerNotificationsEmailChangedEnabled);
            this.SetParamSimple(map, prefix + "MailerNotificationsPhoneChangedEnabled", this.MailerNotificationsPhoneChangedEnabled);
            this.SetParamSimple(map, prefix + "MailerNotificationsIdentityLinkedEnabled", this.MailerNotificationsIdentityLinkedEnabled);
            this.SetParamSimple(map, prefix + "MailerNotificationsIdentityUnLinkedEnabled", this.MailerNotificationsIdentityUnLinkedEnabled);
            this.SetParamSimple(map, prefix + "MailerNotificationsMfaFactorEnrolledEnabled", this.MailerNotificationsMfaFactorEnrolledEnabled);
            this.SetParamSimple(map, prefix + "MailerNotificationsMfaFactorUnEnrolledEnabled", this.MailerNotificationsMfaFactorUnEnrolledEnabled);
            this.SetParamSimple(map, prefix + "MailerUrlPathsConfirmation", this.MailerUrlPathsConfirmation);
            this.SetParamSimple(map, prefix + "MailerUrlPathsEmailChange", this.MailerUrlPathsEmailChange);
            this.SetParamSimple(map, prefix + "MailerUrlPathsInvite", this.MailerUrlPathsInvite);
            this.SetParamSimple(map, prefix + "MailerUrlPathsRecovery", this.MailerUrlPathsRecovery);
            this.SetParamSimple(map, prefix + "PasswordMinLength", this.PasswordMinLength);
            this.SetParamSimple(map, prefix + "PasswordRequiredCharacters", this.PasswordRequiredCharacters);
            this.SetParamSimple(map, prefix + "RateLimitAnonymousUsers", this.RateLimitAnonymousUsers);
            this.SetParamSimple(map, prefix + "RateLimitEmailSent", this.RateLimitEmailSent);
            this.SetParamSimple(map, prefix + "RateLimitOtp", this.RateLimitOtp);
            this.SetParamSimple(map, prefix + "RateLimitSmsSent", this.RateLimitSmsSent);
            this.SetParamSimple(map, prefix + "RateLimitTokenRefresh", this.RateLimitTokenRefresh);
            this.SetParamSimple(map, prefix + "RateLimitVerify", this.RateLimitVerify);
            this.SetParamSimple(map, prefix + "SamlAllowEncryptedAssertions", this.SamlAllowEncryptedAssertions);
            this.SetParamSimple(map, prefix + "SamlEnabled", this.SamlEnabled);
            this.SetParamSimple(map, prefix + "SamlExternalUrl", this.SamlExternalUrl);
            this.SetParamSimple(map, prefix + "SecurityCaptchaEnabled", this.SecurityCaptchaEnabled);
            this.SetParamSimple(map, prefix + "SecurityCaptchaProvider", this.SecurityCaptchaProvider);
            this.SetParamSimple(map, prefix + "SecurityCaptchaSecret", this.SecurityCaptchaSecret);
            this.SetParamSimple(map, prefix + "SecurityManualLinkingEnabled", this.SecurityManualLinkingEnabled);
            this.SetParamSimple(map, prefix + "SecurityRefreshTokenReuseInterval", this.SecurityRefreshTokenReuseInterval);
            this.SetParamSimple(map, prefix + "SecurityUpdatePwdReAuth", this.SecurityUpdatePwdReAuth);
            this.SetParamSimple(map, prefix + "SiteUrl", this.SiteUrl);
            this.SetParamSimple(map, prefix + "SmsAUTOCONFIRM", this.SmsAUTOCONFIRM);
            this.SetParamSimple(map, prefix + "SmsMaxFrequency", this.SmsMaxFrequency);
            this.SetParamSimple(map, prefix + "SmsOtpExp", this.SmsOtpExp);
            this.SetParamSimple(map, prefix + "SmsOtpLength", this.SmsOtpLength);
            this.SetParamSimple(map, prefix + "SmsProvider", this.SmsProvider);
            this.SetParamSimple(map, prefix + "SmsTestOtp", this.SmsTestOtp);
            this.SetParamSimple(map, prefix + "SmtpAdminEmail", this.SmtpAdminEmail);
            this.SetParamSimple(map, prefix + "SmtpHeaders", this.SmtpHeaders);
            this.SetParamSimple(map, prefix + "SmtpHost", this.SmtpHost);
            this.SetParamSimple(map, prefix + "SmtpLoggingEnabled", this.SmtpLoggingEnabled);
            this.SetParamSimple(map, prefix + "SmtpMaxFrequency", this.SmtpMaxFrequency);
            this.SetParamSimple(map, prefix + "SmtpPass", this.SmtpPass);
            this.SetParamSimple(map, prefix + "SmtpPort", this.SmtpPort);
            this.SetParamSimple(map, prefix + "SmtpSenderName", this.SmtpSenderName);
            this.SetParamSimple(map, prefix + "SmtpUser", this.SmtpUser);
            this.SetParamSimple(map, prefix + "UriAllowList", this.UriAllowList);
            this.SetParamSimple(map, prefix + "SecurityUpdatePwdCurrentPwd", this.SecurityUpdatePwdCurrentPwd);
            this.SetParamSimple(map, prefix + "ExternalAppleEmailOptional", this.ExternalAppleEmailOptional);
            this.SetParamSimple(map, prefix + "SmsTestOtpValidUntil", this.SmsTestOtpValidUntil);
            this.SetParamSimple(map, prefix + "SmsBYOAuthType", this.SmsBYOAuthType);
            this.SetParamSimple(map, prefix + "SmsBYOSecretId", this.SmsBYOSecretId);
            this.SetParamSimple(map, prefix + "SmsBYOSecretKey", this.SmsBYOSecretKey);
            this.SetParamSimple(map, prefix + "SmsBYOCredentialKeyId", this.SmsBYOCredentialKeyId);
            this.SetParamSimple(map, prefix + "SmsBYOSdkAppId", this.SmsBYOSdkAppId);
            this.SetParamSimple(map, prefix + "SmsBYOSignName", this.SmsBYOSignName);
            this.SetParamSimple(map, prefix + "SmsBYOTemplateId", this.SmsBYOTemplateId);
            this.SetParamSimple(map, prefix + "SmsBYOSenderId", this.SmsBYOSenderId);
            this.SetParamSimple(map, prefix + "SmsBYOTemplateExtendParam", this.SmsBYOTemplateExtendParam);
            this.SetParamSimple(map, prefix + "SmsBYOType", this.SmsBYOType);
            this.SetParamSimple(map, prefix + "SmsBYOFunctionName", this.SmsBYOFunctionName);
            this.SetParamSimple(map, prefix + "ExternalGoogleEnabled", this.ExternalGoogleEnabled);
            this.SetParamSimple(map, prefix + "ExternalGoogleClientId", this.ExternalGoogleClientId);
            this.SetParamSimple(map, prefix + "ExternalGoogleSecret", this.ExternalGoogleSecret);
            this.SetParamSimple(map, prefix + "ExternalGoogleAdditionalClientIds", this.ExternalGoogleAdditionalClientIds);
            this.SetParamSimple(map, prefix + "ExternalGoogleSkipNonceCheck", this.ExternalGoogleSkipNonceCheck);
        }
    }
}

