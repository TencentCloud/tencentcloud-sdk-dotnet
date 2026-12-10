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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ClusterAsGroupAttribute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 伸缩组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingGroupId")]
        public string AutoScalingGroupId{ get; set; }

        /// <summary>
        /// 是否开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingGroupEnabled")]
        public bool? AutoScalingGroupEnabled{ get; set; }

        /// <summary>
        /// 伸缩组最大最小实例数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoScalingGroupRange")]
        public AutoScalingGroupRange AutoScalingGroupRange{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoScalingGroupId", this.AutoScalingGroupId);
            this.SetParamSimple(map, prefix + "AutoScalingGroupEnabled", this.AutoScalingGroupEnabled);
            this.SetParamObj(map, prefix + "AutoScalingGroupRange.", this.AutoScalingGroupRange);
        }
    }
}

