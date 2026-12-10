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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class SecurityGroupLimitSet : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 每个项目每个地域可创建安全组数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupLimit")]
        public ulong? SecurityGroupLimit{ get; set; }

        /// <summary>
        /// 安全组下的最大规则数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupPolicyLimit")]
        public ulong? SecurityGroupPolicyLimit{ get; set; }

        /// <summary>
        /// 安全组下嵌套安全组规则数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferedSecurityGroupLimit")]
        public ulong? ReferedSecurityGroupLimit{ get; set; }

        /// <summary>
        /// 单安全组关联实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupInstanceLimit")]
        public ulong? SecurityGroupInstanceLimit{ get; set; }

        /// <summary>
        /// 实例关联安全组数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceSecurityGroupLimit")]
        public ulong? InstanceSecurityGroupLimit{ get; set; }

        /// <summary>
        /// 安全组展开后的规则数限制
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupExtendedPolicyLimit")]
        public ulong? SecurityGroupExtendedPolicyLimit{ get; set; }

        /// <summary>
        /// 被引用的安全组关联CVM、ENI的实例配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupReferedCvmAndEniLimit")]
        public ulong? SecurityGroupReferedCvmAndEniLimit{ get; set; }

        /// <summary>
        /// 被引用的安全组关联数据库、LB等服务实例配额
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupReferedSvcLimit")]
        public ulong? SecurityGroupReferedSvcLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecurityGroupLimit", this.SecurityGroupLimit);
            this.SetParamSimple(map, prefix + "SecurityGroupPolicyLimit", this.SecurityGroupPolicyLimit);
            this.SetParamSimple(map, prefix + "ReferedSecurityGroupLimit", this.ReferedSecurityGroupLimit);
            this.SetParamSimple(map, prefix + "SecurityGroupInstanceLimit", this.SecurityGroupInstanceLimit);
            this.SetParamSimple(map, prefix + "InstanceSecurityGroupLimit", this.InstanceSecurityGroupLimit);
            this.SetParamSimple(map, prefix + "SecurityGroupExtendedPolicyLimit", this.SecurityGroupExtendedPolicyLimit);
            this.SetParamSimple(map, prefix + "SecurityGroupReferedCvmAndEniLimit", this.SecurityGroupReferedCvmAndEniLimit);
            this.SetParamSimple(map, prefix + "SecurityGroupReferedSvcLimit", this.SecurityGroupReferedSvcLimit);
        }
    }
}

