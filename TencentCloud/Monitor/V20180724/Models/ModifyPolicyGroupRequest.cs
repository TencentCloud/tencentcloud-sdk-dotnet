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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class ModifyPolicyGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>固定值，为&quot;monitor&quot;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Module")]
        public string Module{ get; set; }

        /// <summary>
        /// <p>策略组id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public long? GroupId{ get; set; }

        /// <summary>
        /// <p>告警类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ViewName")]
        public string ViewName{ get; set; }

        /// <summary>
        /// <p>策略组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>是否复合告警</p><p>枚举值：</p><ul><li>1： 所有指标告警条件都达到才告警</li><li>0： 任意指标告警条件达到都告警</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsUnionRule")]
        public long? IsUnionRule{ get; set; }

        /// <summary>
        /// <p>指标告警条件规则，不填表示删除已有的所有指标告警条件规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Conditions")]
        public ModifyPolicyGroupCondition[] Conditions{ get; set; }

        /// <summary>
        /// <p>事件告警条件，不填表示删除已有的事件告警条件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventConditions")]
        public ModifyPolicyGroupEventCondition[] EventConditions{ get; set; }

        /// <summary>
        /// <p>模板策略组id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConditionTempGroupId")]
        public long? ConditionTempGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Module", this.Module);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "ViewName", this.ViewName);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "IsUnionRule", this.IsUnionRule);
            this.SetParamArrayObj(map, prefix + "Conditions.", this.Conditions);
            this.SetParamArrayObj(map, prefix + "EventConditions.", this.EventConditions);
            this.SetParamSimple(map, prefix + "ConditionTempGroupId", this.ConditionTempGroupId);
        }
    }
}

