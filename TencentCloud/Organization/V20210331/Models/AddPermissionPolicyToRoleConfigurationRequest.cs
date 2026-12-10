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

    public class AddPermissionPolicyToRoleConfigurationRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>空间 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>权限配置 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleConfigurationId")]
        public string RoleConfigurationId{ get; set; }

        /// <summary>
        /// <p>权限策略类型。取值：  System：系统策略。复用 CAM 的系统策略。 Custom: 自定义策略。按照 CAM 权限策略语法和结构编写的自定义策略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RolePolicyType")]
        public string RolePolicyType{ get; set; }

        /// <summary>
        /// <p>权限策略名称，长度最大为 20策略，每个策略长度最大32个字符。如果要添加系统策略，建议使用RolePolicies参数。自定义策略时，数组长度最大为1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RolePolicyNames")]
        public string[] RolePolicyNames{ get; set; }

        /// <summary>
        /// <p>添加的系统策略详情。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RolePolicies")]
        public PolicyDetail[] RolePolicies{ get; set; }

        /// <summary>
        /// <p>自定义策略内容。长度：最大 4096 个字符。当RolePolicyType为Inline时，该参数必须配置。关于权限策略的语法和结构，请参见权限策略语法和结构。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomPolicyDocument")]
        public string CustomPolicyDocument{ get; set; }

        /// <summary>
        /// <p>自定义策略内容列表（跟RolePolicyNames一一对应）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomPolicyDocuments")]
        public string[] CustomPolicyDocuments{ get; set; }

        /// <summary>
        /// <p>是否公共策略</p><p>枚举值：</p><ul><li>1： 是</li><li>0： 不是</li></ul><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyType")]
        public long? PolicyType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "RoleConfigurationId", this.RoleConfigurationId);
            this.SetParamSimple(map, prefix + "RolePolicyType", this.RolePolicyType);
            this.SetParamArraySimple(map, prefix + "RolePolicyNames.", this.RolePolicyNames);
            this.SetParamArrayObj(map, prefix + "RolePolicies.", this.RolePolicies);
            this.SetParamSimple(map, prefix + "CustomPolicyDocument", this.CustomPolicyDocument);
            this.SetParamArraySimple(map, prefix + "CustomPolicyDocuments.", this.CustomPolicyDocuments);
            this.SetParamSimple(map, prefix + "PolicyType", this.PolicyType);
        }
    }
}

