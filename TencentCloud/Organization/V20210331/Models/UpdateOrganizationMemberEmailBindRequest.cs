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

namespace TencentCloud.Organization.V20210331.Models
{
    using System.Collections.Generic;

    public class UpdateOrganizationMemberEmailBindRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>成员Uin。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberUin")]
        public long? MemberUin{ get; set; }

        /// <summary>
        /// <p>绑定ID。可以通过<a href="https://cloud.tencent.com/document/product/850/93332">DescribeOrganizationMemberEmailBind</a>获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindId")]
        public long? BindId{ get; set; }

        /// <summary>
        /// <p>邮箱地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// <p>国际区号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryCode")]
        public string CountryCode{ get; set; }

        /// <summary>
        /// <p>手机号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// <p>是否同步联系手机</p><p>枚举值：</p><ul><li>true： 同步</li><li>false： 不同步</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSyncReceiver")]
        public bool? IsSyncReceiver{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MemberUin", this.MemberUin);
            this.SetParamSimple(map, prefix + "BindId", this.BindId);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "CountryCode", this.CountryCode);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "IsSyncReceiver", this.IsSyncReceiver);
        }
    }
}

