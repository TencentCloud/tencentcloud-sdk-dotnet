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

namespace TencentCloud.Cme.V20191029.Models
{
    using System.Collections.Generic;

    public class AccountInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户 Id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// <p>用户手机号码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// <p>用户昵称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// <p>账号状态，取值：</p><li>Normal：有效；</li><li>Stopped：无效。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>账户的创建时间。</p><p>参数格式：使用 ISO 日期格式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
        }
    }
}

