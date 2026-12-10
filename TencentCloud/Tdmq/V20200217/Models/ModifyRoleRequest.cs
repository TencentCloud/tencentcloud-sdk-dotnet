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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class ModifyRoleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 角色名称，不支持中字以及除了短线和下划线外的特殊字符且长度必须大于0且小等于32。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleName")]
        public string RoleName{ get; set; }

        /// <summary>
        /// 必填字段，集群Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 备注说明，长度必须大等于0且小等于128。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 批量绑定名字空间信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentRoleSets")]
        public EnvironmentRoleSet[] EnvironmentRoleSets{ get; set; }

        /// <summary>
        /// 全部解绑名字空间，设置为 true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnbindAllEnvironment")]
        public bool? UnbindAllEnvironment{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoleName", this.RoleName);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamArrayObj(map, prefix + "EnvironmentRoleSets.", this.EnvironmentRoleSets);
            this.SetParamSimple(map, prefix + "UnbindAllEnvironment", this.UnbindAllEnvironment);
        }
    }
}

