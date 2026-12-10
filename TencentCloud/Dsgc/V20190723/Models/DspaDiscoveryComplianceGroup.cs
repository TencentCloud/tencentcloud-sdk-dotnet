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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class DspaDiscoveryComplianceGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 合规组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceGroupId")]
        public long? ComplianceGroupId{ get; set; }

        /// <summary>
        /// 合规组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 合规组描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 合规组类型；0 默认合规组，1 系统合规组（除默认合规组外）, 2 自定义合规组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceGroupType")]
        public long? ComplianceGroupType{ get; set; }

        /// <summary>
        /// 合规组对应的规则项
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComplianceGroupRules")]
        public DspaDiscoveryComplianceGroupRuleInfo[] ComplianceGroupRules{ get; set; }

        /// <summary>
        /// 合规组对应的分级组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelGroupId")]
        public ulong? LevelGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ComplianceGroupId", this.ComplianceGroupId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ComplianceGroupType", this.ComplianceGroupType);
            this.SetParamArrayObj(map, prefix + "ComplianceGroupRules.", this.ComplianceGroupRules);
            this.SetParamSimple(map, prefix + "LevelGroupId", this.LevelGroupId);
        }
    }
}

