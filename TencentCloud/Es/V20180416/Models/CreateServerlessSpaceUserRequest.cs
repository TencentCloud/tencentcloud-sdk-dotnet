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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class CreateServerlessSpaceUserRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>空间的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpaceId")]
        public string SpaceId{ get; set; }

        /// <summary>
        /// <p>创建索引的用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// <p>创建索引的密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// <p>索引权限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivilegeType")]
        public long? PrivilegeType{ get; set; }

        /// <summary>
        /// <p>子用户角色类型</p><p>枚举值：</p><ul><li>0： 指定索引 / 部分索引（用户设置）</li><li>1： 所有索引（当前及未来创建的，用户设置）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleType")]
        public long? RoleType{ get; set; }

        /// <summary>
        /// <p>索引名称数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndicesScope")]
        public string[] IndicesScope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SpaceId", this.SpaceId);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "PrivilegeType", this.PrivilegeType);
            this.SetParamSimple(map, prefix + "RoleType", this.RoleType);
            this.SetParamArraySimple(map, prefix + "IndicesScope.", this.IndicesScope);
        }
    }
}

