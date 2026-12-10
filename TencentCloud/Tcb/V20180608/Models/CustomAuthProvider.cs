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

    public class CustomAuthProvider : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Provider主键(UUID)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>Provider标识(以custom:开头)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identifier")]
        public string Identifier{ get; set; }

        /// <summary>
        /// <p>身份源类型，创建后不可改。最大 256 字符。</p><p>枚举值：</p><ul><li>oauth2： oauth2类型</li><li>oidc： oidc类型</li><li>saml： saml类型</li><li>cas： cas类型</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderType")]
        public string ProviderType{ get; set; }

        /// <summary>
        /// <p>展示名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>OAuth client id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientId")]
        public string ClientId{ get; set; }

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
        /// <p>用户属性映射规则。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;email&quot;:&quot;$.email&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttributeMapping")]
        public string AttributeMapping{ get; set; }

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
        /// <p>OIDC Issuer(仅oidc)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Issuer")]
        public string Issuer{ get; set; }

        /// <summary>
        /// <p>OIDC Discovery URL(仅oidc)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiscoveryUrl")]
        public string DiscoveryUrl{ get; set; }

        /// <summary>
        /// <p>跳过nonce校验(仅oidc)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SkipNonceCheck")]
        public bool? SkipNonceCheck{ get; set; }

        /// <summary>
        /// <p>授权端点(仅oauth2)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationUrl")]
        public string AuthorizationUrl{ get; set; }

        /// <summary>
        /// <p>Token端点(仅oauth2)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenUrl")]
        public string TokenUrl{ get; set; }

        /// <summary>
        /// <p>查询用户端点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserInfoUrl")]
        public string UserInfoUrl{ get; set; }

        /// <summary>
        /// <p>JWKS URI(仅oauth2)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JwksUri")]
        public string JwksUri{ get; set; }

        /// <summary>
        /// <p>创建时间(RFC3339)(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>更新时间(RFC3339)(RFC3339, UTC+0, 格式 YYYY-MM-DDTHH:mm:ssZ)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// <p>SAML 协议的专属配置对象，即该身份源对接的 IdP 元数据与断言解析规则。仅当身份源类型为 SAML（ProviderType=saml）时返回；OAuth/OIDC、CAS 身份源的响应中不含该字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Saml")]
        public CustomSamlProvider Saml{ get; set; }

        /// <summary>
        /// <p>可选，CAS 专属，ProviderType=cas 时生效。<br>CAS IdP serviceValidate 响应中用户名属性的取值键，即从认证成功报文里提取用户唯一标识的字段名。未配置时数据面按 “user”取值。支持点路径下钻嵌套结构，如 attributes.uid</p><p>默认值：user</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameAttribute")]
        public string NameAttribute{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Identifier", this.Identifier);
            this.SetParamSimple(map, prefix + "ProviderType", this.ProviderType);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ClientId", this.ClientId);
            this.SetParamArraySimple(map, prefix + "AcceptableClientIds.", this.AcceptableClientIds);
            this.SetParamArraySimple(map, prefix + "Scopes.", this.Scopes);
            this.SetParamSimple(map, prefix + "AttributeMapping", this.AttributeMapping);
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
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamObj(map, prefix + "Saml.", this.Saml);
            this.SetParamSimple(map, prefix + "NameAttribute", this.NameAttribute);
        }
    }
}

