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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class ListEntitiesForPolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 策略 id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public ulong? PolicyId{ get; set; }

        /// <summary>
        /// 页码，默认值是 1，从 1 开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Page")]
        public ulong? Page{ get; set; }

        /// <summary>
        /// 每页大小，默认值是 20
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rp")]
        public ulong? Rp{ get; set; }

        /// <summary>
        /// 可取值 'All'、'User'、'Group' 和 'Role'，'All' 表示获取所有实体类型，'User' 表示只获取子账号，'Group' 表示只获取用户组，'Role' 表示只获取角色，默认取 'All'
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EntityFilter")]
        public string EntityFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "Page", this.Page);
            this.SetParamSimple(map, prefix + "Rp", this.Rp);
            this.SetParamSimple(map, prefix + "EntityFilter", this.EntityFilter);
        }
    }
}

