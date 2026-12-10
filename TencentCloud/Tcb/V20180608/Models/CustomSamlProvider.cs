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

    public class CustomSamlProvider : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>IdP 断言里的属性 → 本地用户元数据的映射规则。<br>注意：未配置时，返回里没有这个键——此时登录后用户拿不到任何属性，只有 NameID 作为标识（通常表现为没有邮箱/姓名）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttributeMapping")]
        public string AttributeMapping{ get; set; }

        /// <summary>
        /// <p>从 IdP 元数据里解析出的 entityID，是 IdP 在全球唯一的身份标识，SP 用它校验收到的断言确实来自该 IdP（签发者校验），也用于标识元数据归属。<br>注意：修改 metadata 时 EntityID 必须和已注册的一致，否则会校验不通过报错。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityId")]
        public string EntityId{ get; set; }

        /// <summary>
        /// <p>IdP 的 SAML 元数据 XML 落库内容，里面包含 SSO 跳转地址（SingleSignOnService）、绑定方式（HTTP-POST/HTTP-Redirect）、签名证书（X509Certificate）等，是每次登录发断言验证的实际依据。</p><p>场景与注意：<br>用 MetadataUrl 创建时，服务端会拉取并存成 MetadataXml，所以返回里两个都有值；<br>只传 XML 不传 URL 的场景有过期风险：IdP 证书过期前必须人工重新上传 XML，否则登录会失败。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataXml")]
        public string MetadataXml{ get; set; }

        /// <summary>
        /// <p>SP 发 AuthnRequest 时要求的 NameIDPolicy.Format，决定 IdP 用什么形式返回用户主体标识。<br>示例值：<br>不传，运行时按 SP 默认的 persistent 处理；<br>urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress — 主体即邮箱（会被转小写并回填 email）；<br>urn:oasis:names:tc:SAML:2.0:nameid-format:persistent — 稳定不透明 ID（如 UUID）；<br>urn:oasis:names:tc:SAML:2.0:nameid-format:transient — 每次都变（不要用于生产，无法识别用户）；<br>urn:oasis:names:tc:SAML:1.1:nameid-format:unspecified — 由 IdP 决定；</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameIdFormat")]
        public string NameIdFormat{ get; set; }

        /// <summary>
        /// <p>IdP 元数据的 HTTPS 来源地址，是「自维护」选项。<br>场景与优势：登录时（ACS 阶段）若判定元数据已陈旧（IsSAMLMetadataStale），服务端会自动重新拉取并更新 MetadataXml——IdP 轮换证书时无需人工介入。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetadataUrl")]
        public string MetadataUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AttributeMapping", this.AttributeMapping);
            this.SetParamSimple(map, prefix + "EntityId", this.EntityId);
            this.SetParamSimple(map, prefix + "MetadataXml", this.MetadataXml);
            this.SetParamSimple(map, prefix + "NameIdFormat", this.NameIdFormat);
            this.SetParamSimple(map, prefix + "MetadataUrl", this.MetadataUrl);
        }
    }
}

