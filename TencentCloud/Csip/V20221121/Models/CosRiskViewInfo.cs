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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CosRiskViewInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// 策略名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// 策略id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyId")]
        public string PolicyId{ get; set; }

        /// <summary>
        /// 策略分类
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyType")]
        public long? PolicyType{ get; set; }

        /// <summary>
        /// 策略风险等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyRiskLevel")]
        public long? PolicyRiskLevel{ get; set; }

        /// <summary>
        /// 策略描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyDescription")]
        public string PolicyDescription{ get; set; }

        /// <summary>
        /// 待处理的桶数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleBucketCount")]
        public long? HandleBucketCount{ get; set; }

        /// <summary>
        /// 最近风险检出时间Unix时间单位毫秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTimestamp")]
        public long? LastScanTimestamp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "PolicyId", this.PolicyId);
            this.SetParamSimple(map, prefix + "PolicyType", this.PolicyType);
            this.SetParamSimple(map, prefix + "PolicyRiskLevel", this.PolicyRiskLevel);
            this.SetParamSimple(map, prefix + "PolicyDescription", this.PolicyDescription);
            this.SetParamSimple(map, prefix + "HandleBucketCount", this.HandleBucketCount);
            this.SetParamSimple(map, prefix + "LastScanTimestamp", this.LastScanTimestamp);
        }
    }
}

