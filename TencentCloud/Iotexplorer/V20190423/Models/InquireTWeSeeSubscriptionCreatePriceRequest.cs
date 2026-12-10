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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class InquireTWeSeeSubscriptionCreatePriceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 算法类型。可选值：
        /// 
        /// - `VID_COMP`：视频理解
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// 套餐规格。可选值：
        /// 
        /// - `BASIC`：包年包月基础版（适用于视频理解）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTier")]
        public string ServiceTier{ get; set; }

        /// <summary>
        /// 订阅购买时长，单位：月，支持 1-60
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public long? Period{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamSimple(map, prefix + "ServiceTier", this.ServiceTier);
            this.SetParamSimple(map, prefix + "Period", this.Period);
        }
    }
}

