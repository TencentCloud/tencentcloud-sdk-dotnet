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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class Guild : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>公会唯一ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GuildId")]
        public string GuildId{ get; set; }

        /// <summary>
        /// <p>公会名称，允许空串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GuildName")]
        public string GuildName{ get; set; }

        /// <summary>
        /// <p>公会签名，允许空串</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GuildSignature")]
        public string GuildSignature{ get; set; }

        /// <summary>
        /// <p>公会会长账号ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresidentUserId")]
        public string PresidentUserId{ get; set; }

        /// <summary>
        /// <p>公会会长角色ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresidentRoleId")]
        public string PresidentRoleId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GuildId", this.GuildId);
            this.SetParamSimple(map, prefix + "GuildName", this.GuildName);
            this.SetParamSimple(map, prefix + "GuildSignature", this.GuildSignature);
            this.SetParamSimple(map, prefix + "PresidentUserId", this.PresidentUserId);
            this.SetParamSimple(map, prefix + "PresidentRoleId", this.PresidentRoleId);
        }
    }
}

