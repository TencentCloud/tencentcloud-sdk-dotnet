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

namespace TencentCloud.Tbaas.V20180416.Models
{
    using System.Collections.Generic;

    public class AuthData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>成员类型:0个人，1企业</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberType")]
        public string MemberType{ get; set; }

        /// <summary>
        /// <p>成员名称:个人姓名或企业名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberName")]
        public string MemberName{ get; set; }

        /// <summary>
        /// <p>成员地域:0大陆、1港澳、2台湾、3外籍</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberArea")]
        public string MemberArea{ get; set; }

        /// <summary>
        /// <p>实名认证方式:0未知，1有效证件，2财富通，3银行卡，4微信，5手Q</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public string AuthType{ get; set; }

        /// <summary>
        /// <p>企业认证类型:0营业执照号认证,1社会信用代码认证,2非盈利机构认证；type=1时才关注这个字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthenticateType")]
        public string AuthenticateType{ get; set; }

        /// <summary>
        /// <p>证件类型:身份证号/护照/回乡证/台胞证/营业执照号/社会信用代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardType")]
        public string IdCardType{ get; set; }

        /// <summary>
        /// <p>证件号码:身份证号/护照/回乡证/台胞证/营业执照号/社会信用代码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCard")]
        public string IdCard{ get; set; }

        /// <summary>
        /// <p>组织结构代码:0营业执照号认证,1社会信用代码认证,2非盈利机构认证；type=1时才关注这个字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrgCode")]
        public string OrgCode{ get; set; }

        /// <summary>
        /// <p>企业联系人</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Contact")]
        public string Contact{ get; set; }

        /// <summary>
        /// <p>实名认证通过时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassTime")]
        public string PassTime{ get; set; }

        /// <summary>
        /// <p>地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MemberType", this.MemberType);
            this.SetParamSimple(map, prefix + "MemberName", this.MemberName);
            this.SetParamSimple(map, prefix + "MemberArea", this.MemberArea);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "AuthenticateType", this.AuthenticateType);
            this.SetParamSimple(map, prefix + "IdCardType", this.IdCardType);
            this.SetParamSimple(map, prefix + "IdCard", this.IdCard);
            this.SetParamSimple(map, prefix + "OrgCode", this.OrgCode);
            this.SetParamSimple(map, prefix + "Contact", this.Contact);
            this.SetParamSimple(map, prefix + "PassTime", this.PassTime);
            this.SetParamSimple(map, prefix + "Address", this.Address);
        }
    }
}

