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

namespace TencentCloud.Tse.V20201207.Models
{
    using System.Collections.Generic;

    public class ModifyAutoScalerResourceStrategyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 网关实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// 策略ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public string StrategyId{ get; set; }

        /// <summary>
        /// 策略名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// 策略描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 指标伸缩配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public CloudNativeAPIGatewayStrategyAutoScalerConfig Config{ get; set; }

        /// <summary>
        /// 定时伸缩配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronScalerConfig")]
        [System.Obsolete]
        public CloudNativeAPIGatewayStrategyCronScalerConfig CronScalerConfig{ get; set; }

        /// <summary>
        /// 最大节点数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxReplicas")]
        [System.Obsolete]
        public long? MaxReplicas{ get; set; }

        /// <summary>
        /// 指标伸缩配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CronConfig")]
        public CloudNativeAPIGatewayStrategyCronScalerConfig CronConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamObj(map, prefix + "CronScalerConfig.", this.CronScalerConfig);
            this.SetParamSimple(map, prefix + "MaxReplicas", this.MaxReplicas);
            this.SetParamObj(map, prefix + "CronConfig.", this.CronConfig);
        }
    }
}

