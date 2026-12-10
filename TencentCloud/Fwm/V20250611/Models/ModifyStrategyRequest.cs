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

    public class ModifyStrategyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 策略Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public string StrategyId{ get; set; }

        /// <summary>
        /// 下发规则接收账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveAccount")]
        public string[] ReceiveAccount{ get; set; }

        /// <summary>
        /// 优先级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sequence")]
        public long? Sequence{ get; set; }

        /// <summary>
        /// 规则组Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// 下发规则接收账号组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveGroup")]
        public string[] ReceiveGroup{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamArraySimple(map, prefix + "ReceiveAccount.", this.ReceiveAccount);
            this.SetParamSimple(map, prefix + "Sequence", this.Sequence);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamArraySimple(map, prefix + "ReceiveGroup.", this.ReceiveGroup);
        }
    }
}

