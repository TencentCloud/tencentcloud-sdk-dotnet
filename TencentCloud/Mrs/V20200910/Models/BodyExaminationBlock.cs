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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class BodyExaminationBlock : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 体温
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BodyTemperature")]
        public BodyTemperatureBlock BodyTemperature{ get; set; }

        /// <summary>
        /// 脉搏
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Pulse")]
        public BodyTemperatureBlock Pulse{ get; set; }

        /// <summary>
        /// 呼吸
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Breathe")]
        public BodyTemperatureBlock Breathe{ get; set; }

        /// <summary>
        /// 血压
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BloodPressure")]
        public BloodPressureBlock BloodPressure{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "BodyTemperature.", this.BodyTemperature);
            this.SetParamObj(map, prefix + "Pulse.", this.Pulse);
            this.SetParamObj(map, prefix + "Breathe.", this.Breathe);
            this.SetParamObj(map, prefix + "BloodPressure.", this.BloodPressure);
        }
    }
}

