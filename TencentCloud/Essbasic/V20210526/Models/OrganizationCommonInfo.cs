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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class OrganizationCommonInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>组织机构名称。<br>请确认该名称与企业营业执照中注册的名称一致。<br>如果名称中包含英文括号()，请使用中文括号（）代替。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrganizationName")]
        public string OrganizationName{ get; set; }

        /// <summary>
        /// <p>组织机构企业统一社会信用代码。<br>请确认该企业统一社会信用代码与企业营业执照中注册的统一社会信用代码一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniformSocialCreditCode")]
        public string UniformSocialCreditCode{ get; set; }

        /// <summary>
        /// <p>组织机构法人的姓名。<br>请确认该企业统一社会信用代码与企业营业执照中注册的法人姓名一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalName")]
        public string LegalName{ get; set; }

        /// <summary>
        /// <p>组织机构法人的证件类型</p><p>枚举值：</p><ul><li>居民身份证： 中国大陆居民身份证</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalIdCardType")]
        public string LegalIdCardType{ get; set; }

        /// <summary>
        /// <p>组织机构法人的证件号码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LegalIdCardNumber")]
        public string LegalIdCardNumber{ get; set; }

        /// <summary>
        /// <p>组织机构超管姓名。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminName")]
        public string AdminName{ get; set; }

        /// <summary>
        /// <p>组织机构超管手机号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminMobile")]
        public string AdminMobile{ get; set; }

        /// <summary>
        /// <p>组织机构超管证件类型</p><p>枚举值：</p><ul><li>居民身份证： 中国大陆居民身份证</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminIdCardType")]
        public string AdminIdCardType{ get; set; }

        /// <summary>
        /// <p>组织机构超管证件号码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdminIdCardNumber")]
        public string AdminIdCardNumber{ get; set; }

        /// <summary>
        /// <p>原超管姓名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldAdminName")]
        public string OldAdminName{ get; set; }

        /// <summary>
        /// <p>原超管手机号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldAdminMobile")]
        public string OldAdminMobile{ get; set; }

        /// <summary>
        /// <p>原超管证件类型</p><p>枚举值：</p><ul><li>居民身份证： 中国大陆居民身份证</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldAdminIdCardType")]
        public string OldAdminIdCardType{ get; set; }

        /// <summary>
        /// <p>原超管证件号码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldAdminIdCardNumber")]
        public string OldAdminIdCardNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OrganizationName", this.OrganizationName);
            this.SetParamSimple(map, prefix + "UniformSocialCreditCode", this.UniformSocialCreditCode);
            this.SetParamSimple(map, prefix + "LegalName", this.LegalName);
            this.SetParamSimple(map, prefix + "LegalIdCardType", this.LegalIdCardType);
            this.SetParamSimple(map, prefix + "LegalIdCardNumber", this.LegalIdCardNumber);
            this.SetParamSimple(map, prefix + "AdminName", this.AdminName);
            this.SetParamSimple(map, prefix + "AdminMobile", this.AdminMobile);
            this.SetParamSimple(map, prefix + "AdminIdCardType", this.AdminIdCardType);
            this.SetParamSimple(map, prefix + "AdminIdCardNumber", this.AdminIdCardNumber);
            this.SetParamSimple(map, prefix + "OldAdminName", this.OldAdminName);
            this.SetParamSimple(map, prefix + "OldAdminMobile", this.OldAdminMobile);
            this.SetParamSimple(map, prefix + "OldAdminIdCardType", this.OldAdminIdCardType);
            this.SetParamSimple(map, prefix + "OldAdminIdCardNumber", this.OldAdminIdCardNumber);
        }
    }
}

