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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class AccessRegionDetial : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 区域ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public string RegionId{ get; set; }

        /// <summary>
        /// 区域的中文或英文名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 可选的并发量取值数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcurrentList")]
        public long?[] ConcurrentList{ get; set; }

        /// <summary>
        /// 可选的带宽取值数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthList")]
        public long?[] BandwidthList{ get; set; }

        /// <summary>
        /// 机房所属大区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionArea")]
        public string RegionArea{ get; set; }

        /// <summary>
        /// 机房所属大区名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionAreaName")]
        public string RegionAreaName{ get; set; }

        /// <summary>
        /// 机房类型, dc表示DataCenter数据中心, ec表示EdgeComputing边缘节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IDCType")]
        public string IDCType{ get; set; }

        /// <summary>
        /// 特性位图，每个bit位代表一种特性，其中：
        /// 0，表示不支持该特性；
        /// 1，表示支持该特性。
        /// 特性位图含义如下（从右往左）：
        /// 第1个bit，支持4层加速；
        /// 第2个bit，支持7层加速；
        /// 第3个bit，支持Http3接入；
        /// 第4个bit，支持IPv6；
        /// 第5个bit，支持精品BGP接入；
        /// 第6个bit，支持三网接入；
        /// 第7个bit，支持接入段Qos加速。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeatureBitmap")]
        public long? FeatureBitmap{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamArraySimple(map, prefix + "ConcurrentList.", this.ConcurrentList);
            this.SetParamArraySimple(map, prefix + "BandwidthList.", this.BandwidthList);
            this.SetParamSimple(map, prefix + "RegionArea", this.RegionArea);
            this.SetParamSimple(map, prefix + "RegionAreaName", this.RegionAreaName);
            this.SetParamSimple(map, prefix + "IDCType", this.IDCType);
            this.SetParamSimple(map, prefix + "FeatureBitmap", this.FeatureBitmap);
        }
    }
}

