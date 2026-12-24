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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class RegisterInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>法人姓名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalName")]
        public string LegalName{ get; set; }

        /// <summary>
        /// <p>社会统一信用代码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uscc")]
        [System.Obsolete]
        public string Uscc{ get; set; }

        /// <summary>
        /// <p>社会统一信用代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnifiedSocialCreditCode")]
        public string UnifiedSocialCreditCode{ get; set; }

        /// <summary>
        /// <p>组织机构企业注册地址。 请确认该企业注册地址与企业营业执照中注册的地址一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationAddress")]
        public string OrganizationAddress{ get; set; }

        /// <summary>
        /// <p>指定企业认证的授权方式 支持多选:</p><ul><li><strong>2</strong>: 法人授权方式</li><li><strong>5</strong>: 授权书+对公打款方式</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationTypes")]
        public ulong?[] AuthorizationTypes{ get; set; }

        /// <summary>
        /// <p>指定企业认证的授权方式:</p><ul><li><strong>2</strong>: 法人授权方式</li><li><strong>5</strong>: 授权书+对公打款方式</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationType")]
        [System.Obsolete]
        public long? AuthorizationType{ get; set; }

        /// <summary>
        /// <p>指定企业认证的授权方式 支持多选:</p><ul><li><strong>1</strong>: 上传营业执照</li><li><strong>2</strong>: 腾讯云快速认证</li><li><strong>3</strong>: 腾讯商户号授权<font color="red">（仅支持小程序端）</font></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationMethods")]
        public ulong?[] AuthorizationMethods{ get; set; }

        /// <summary>
        /// <p>企业证照类型：</p><p>USCC :(默认)工商组织营业执照<br>PRACTICELICENSEOFMEDICALINSTITUTION :医疗机构执业许可证<br>CLINICFILLINGCERTIFICATE:诊所备案证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationIdCardType")]
        public string OrganizationIdCardType{ get; set; }

        /// <summary>
        /// <p>企业创建时候的个性化参数。<br>其中，包括一下内容：<br>LegalNameSame  是否可以编辑法人。<br>UnifiedSocialCreditCodeSame  是否可以编辑证件号码。<br>OrganizationIdCardTypeSame  是否可以更改证照类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegisterInfoOption")]
        public RegisterInfoOption RegisterInfoOption{ get; set; }

        /// <summary>
        /// <p>指定企业认证时超管（经办人）的实名认证方式，支持多选:<br>注： 数组的第一位表示默认认证方式，如果失败会让用户选择设置的认证方式</p><p><img src="https://qcloudimg.tencent-cloud.cn/raw/afd9aae15cbb94f9e6096f2080d4c403.png" alt="image"></p><p>枚举值：</p><ul><li>1： 人脸认证</li><li>11：  微信授权认证（仅微信小程序端支持）</li><li>3： 运营商三要素，需到运营商处比对手机号实名信息（名字、手机号、证件号）校验一致才能成功进行实名认证。（如果是港澳台客户，不支持该参数）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminVerifyTypes")]
        public ulong?[] AdminVerifyTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LegalName", this.LegalName);
            this.SetParamSimple(map, prefix + "Uscc", this.Uscc);
            this.SetParamSimple(map, prefix + "UnifiedSocialCreditCode", this.UnifiedSocialCreditCode);
            this.SetParamSimple(map, prefix + "OrganizationAddress", this.OrganizationAddress);
            this.SetParamArraySimple(map, prefix + "AuthorizationTypes.", this.AuthorizationTypes);
            this.SetParamSimple(map, prefix + "AuthorizationType", this.AuthorizationType);
            this.SetParamArraySimple(map, prefix + "AuthorizationMethods.", this.AuthorizationMethods);
            this.SetParamSimple(map, prefix + "OrganizationIdCardType", this.OrganizationIdCardType);
            this.SetParamObj(map, prefix + "RegisterInfoOption.", this.RegisterInfoOption);
            this.SetParamArraySimple(map, prefix + "AdminVerifyTypes.", this.AdminVerifyTypes);
        }
    }
}

