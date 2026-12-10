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

namespace TencentCloud.Fwm.V20250611.Models
{
    using System.Collections.Generic;

    public class ModifyEdgeAclRuleSequenceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 出入站方向 0=出向，1=入向
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public long? Direction{ get; set; }

        /// <summary>
        /// 规则组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 规则序号调整列表，必须包含所有受影响的规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sequences")]
        public SequenceIndex[] Sequences{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamArrayObj(map, prefix + "Sequences.", this.Sequences);
        }
    }
}

