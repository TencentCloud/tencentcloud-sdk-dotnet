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

    public class ModifyCustomAuthProviderRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>环境id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// <p>Provider标识，oautha2或者oidc类型必须以custom:开头。最大 128 字符。SAML 创建时建议始终传 Identifier，如果不传，删除SAML类型只能拿 Id（UUID）去删，如果SAMLIdentifier这样响应有、回传可删，形成闭环。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identifier")]
        public string Identifier{ get; set; }

        /// <summary>
        /// <p>展示名。最大 128 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>OAuth client id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientId")]
        public string ClientId{ get; set; }

        /// <summary>
        /// <p>OAuth client secret(明文；响应中永不出现)。最大 512 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientSecret")]
        public string ClientSecret{ get; set; }

        /// <summary>
        /// <p>OIDC多audience。最多支持 100 个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceptableClientIds")]
        public string[] AcceptableClientIds{ get; set; }

        /// <summary>
        /// <p>请求scope</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scopes")]
        public string[] Scopes{ get; set; }

        /// <summary>
        /// <p>PKCEEnabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PKCEEnabled")]
        public bool? PKCEEnabled{ get; set; }

        /// <summary>
        /// <p>用户属性映射规则。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;email&quot;:&quot;$.email&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttributeMapping")]
        public string AttributeMapping{ get; set; }

        /// <summary>
        /// <p>把指定 claim 透传进 JWT 的 custom_claims，供 RLS 策略使用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomClaimsAllowList")]
        public string[] CustomClaimsAllowList{ get; set; }

        /// <summary>
        /// <p>额外授权查询参数。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;prompt&quot;:&quot;consent&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationParams")]
        public string AuthorizationParams{ get; set; }

        /// <summary>
        /// <p>启停开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>允许不返回email</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailOptional")]
        public bool? EmailOptional{ get; set; }

        /// <summary>
        /// <p>OIDC Issuer(仅oidc)。最大 512 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Issuer")]
        public string Issuer{ get; set; }

        /// <summary>
        /// <p>OIDC Discovery URL(仅oidc)。最大 1024 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscoveryUrl")]
        public string DiscoveryUrl{ get; set; }

        /// <summary>
        /// <p>跳过nonce校验(仅oidc)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipNonceCheck")]
        public bool? SkipNonceCheck{ get; set; }

        /// <summary>
        /// <p>授权端点(仅oauth2)。最大 1024 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationUrl")]
        public string AuthorizationUrl{ get; set; }

        /// <summary>
        /// <p>Token端点(仅oauth2)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenUrl")]
        public string TokenUrl{ get; set; }

        /// <summary>
        /// <p>查询用户信息端点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserInfoUrl")]
        public string UserInfoUrl{ get; set; }

        /// <summary>
        /// <p>JWKS URI(仅oauth2)。最大 1024 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JwksUri")]
        public string JwksUri{ get; set; }

        /// <summary>
        /// <p>IdP 在内网/无发布地址，管理员从 IdP 控制台导出 XML 粘贴</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataXml")]
        public string MetadataXml{ get; set; }

        /// <summary>
        /// <p>IdP 有公网可达的元数据发布地址（Okta、Entra ID、Keycloak 都有），证书轮换时无需人工更新</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataUrl")]
        public string MetadataUrl{ get; set; }

        /// <summary>
        /// <p>控制 SP 发起认证请求时 AuthnRequest.NameIDPolicy.Format 的值，即「要求 IdP 用什么形式标识用户」。影响登录后拿到的用户 ID 形态。</p><p>枚举值：</p><ul><li>不传： 用户ID以SP 元数据声明 persistent，大多数 IdP，可以获取到稳定不透明 ID（如 UUID）。</li><li>urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress： 用户 ID 即邮箱（会转小写，同时回填 email），IdP 用邮箱做主体，或你希望 SAML 用户与邮箱账户打通。</li><li>urn:oasis:names:tc:SAML:2.0:nameid-format:persistent： 显式要求持久 ID，某些 IdP 要求显式声明。</li><li>urn:oasis:names:tc:SAML:2.0:nameid-format:transient： 每次断言都变的临时 ID，基本别用：无法识别同一用户（代码注释明确说它不能用于标识用户）。</li><li>urn:oasis:names:tc:SAML:1.1:nameid-format:unspecified： SP不指定，由 IdP 决定，IdP 不接受任何 format 要求时的兜底。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameIdFormat")]
        public string NameIdFormat{ get; set; }

        /// <summary>
        /// <p>身份源类型，创建后不可改。最大 256 字符。</p><p>枚举值：</p><ul><li>oauth2： oauth2类型</li><li>oidc： oidc类型</li><li>saml： saml类型</li><li>cas： cas类型</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderType")]
        public string ProviderType{ get; set; }

        /// <summary>
        /// <p>可选，CAS 专属，ProviderType=cas 时生效。CAS IdP serviceValidate 响应中用户名属性的取值键，即从认证成功报文里提取用户唯一标识的字段名。未配置时数据面按 “user”取值。支持点路径下钻嵌套结构，如 attributes.uid</p><p>默认值：user</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameAttribute")]
        public string NameAttribute{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "Identifier", this.Identifier);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ClientId", this.ClientId);
            this.SetParamSimple(map, prefix + "ClientSecret", this.ClientSecret);
            this.SetParamArraySimple(map, prefix + "AcceptableClientIds.", this.AcceptableClientIds);
            this.SetParamArraySimple(map, prefix + "Scopes.", this.Scopes);
            this.SetParamSimple(map, prefix + "PKCEEnabled", this.PKCEEnabled);
            this.SetParamSimple(map, prefix + "AttributeMapping", this.AttributeMapping);
            this.SetParamArraySimple(map, prefix + "CustomClaimsAllowList.", this.CustomClaimsAllowList);
            this.SetParamSimple(map, prefix + "AuthorizationParams", this.AuthorizationParams);
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "EmailOptional", this.EmailOptional);
            this.SetParamSimple(map, prefix + "Issuer", this.Issuer);
            this.SetParamSimple(map, prefix + "DiscoveryUrl", this.DiscoveryUrl);
            this.SetParamSimple(map, prefix + "SkipNonceCheck", this.SkipNonceCheck);
            this.SetParamSimple(map, prefix + "AuthorizationUrl", this.AuthorizationUrl);
            this.SetParamSimple(map, prefix + "TokenUrl", this.TokenUrl);
            this.SetParamSimple(map, prefix + "UserInfoUrl", this.UserInfoUrl);
            this.SetParamSimple(map, prefix + "JwksUri", this.JwksUri);
            this.SetParamSimple(map, prefix + "MetadataXml", this.MetadataXml);
            this.SetParamSimple(map, prefix + "MetadataUrl", this.MetadataUrl);
            this.SetParamSimple(map, prefix + "NameIdFormat", this.NameIdFormat);
            this.SetParamSimple(map, prefix + "ProviderType", this.ProviderType);
            this.SetParamSimple(map, prefix + "NameAttribute", this.NameAttribute);
        }
    }
}

