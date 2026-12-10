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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class DescribeCrossBorderFlowMonitorRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 源地域。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceRegion")]
        public string SourceRegion{ get; set; }

        /// <summary>
        /// 目的地域。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationRegion")]
        public string DestinationRegion{ get; set; }

        /// <summary>
        /// 云联网ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnId")]
        public string CcnId{ get; set; }

        /// <summary>
        /// 云联网所属账号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnUin")]
        public string CcnUin{ get; set; }

        /// <summary>
        /// 时间粒度。单位为:秒，如60为60s的时间粒度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public long? Period{ get; set; }

        /// <summary>
        /// 开始时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 结束时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceRegion", this.SourceRegion);
            this.SetParamSimple(map, prefix + "DestinationRegion", this.DestinationRegion);
            this.SetParamSimple(map, prefix + "CcnId", this.CcnId);
            this.SetParamSimple(map, prefix + "CcnUin", this.CcnUin);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

