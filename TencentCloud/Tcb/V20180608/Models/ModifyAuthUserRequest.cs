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

    public class ModifyAuthUserRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>环境id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// <p>用户UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>邮箱(可选)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// <p>手机号(可选)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// <p>密码(可选)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// <p>直接标记邮箱已确认</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailConfirm")]
        public bool? EmailConfirm{ get; set; }

        /// <summary>
        /// <p>直接标记手机已确认</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneConfirm")]
        public bool? PhoneConfirm{ get; set; }

        /// <summary>
        /// <p>用户自定义资料。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;username&quot;:&quot;alice&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserMetadata")]
        public string UserMetadata{ get; set; }

        /// <summary>
        /// <p>管理员维度metadata(用户不可改)。因云API不支持对象类型，此处传 JSON 字符串，如 {&quot;role&quot;:&quot;admin&quot;}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppMetadata")]
        public string AppMetadata{ get; set; }

        /// <summary>
        /// <p>封禁时长：&quot;876000h&quot;=永久封禁；&quot;none&quot;=解封。最大 32 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BanDuration")]
        public string BanDuration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "EmailConfirm", this.EmailConfirm);
            this.SetParamSimple(map, prefix + "PhoneConfirm", this.PhoneConfirm);
            this.SetParamSimple(map, prefix + "UserMetadata", this.UserMetadata);
            this.SetParamSimple(map, prefix + "AppMetadata", this.AppMetadata);
            this.SetParamSimple(map, prefix + "BanDuration", this.BanDuration);
        }
    }
}

