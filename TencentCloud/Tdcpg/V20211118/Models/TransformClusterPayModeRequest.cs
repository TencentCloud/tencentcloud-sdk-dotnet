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

namespace TencentCloud.Tdcpg.V20211118.Models
{
    using System.Collections.Generic;

    public class TransformClusterPayModeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 当前付费模式，目前只支持：POSTPAID_BY_HOUR(按小时后付费)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentPayMode")]
        public string CurrentPayMode{ get; set; }

        /// <summary>
        /// 目标付费模式，目前只支持：PREPAID(预付费)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetPayMode")]
        public string TargetPayMode{ get; set; }

        /// <summary>
        /// 购买时长，单位：月。取值范围为[1,60]，默认值为1。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "CurrentPayMode", this.CurrentPayMode);
            this.SetParamSimple(map, prefix + "TargetPayMode", this.TargetPayMode);
            this.SetParamSimple(map, prefix + "Period", this.Period);
        }
    }
}

