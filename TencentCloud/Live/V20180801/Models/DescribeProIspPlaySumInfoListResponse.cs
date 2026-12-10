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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class DescribeProIspPlaySumInfoListResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 总流量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalFlux")]
        public float? TotalFlux{ get; set; }

        /// <summary>
        /// 总请求数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRequest")]
        public ulong? TotalRequest{ get; set; }

        /// <summary>
        /// 统计的类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatType")]
        public string StatType{ get; set; }

        /// <summary>
        /// 每页的记录数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// 页号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNum")]
        public ulong? PageNum{ get; set; }

        /// <summary>
        /// 总记录数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalNum")]
        public ulong? TotalNum{ get; set; }

        /// <summary>
        /// 总页数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPage")]
        public ulong? TotalPage{ get; set; }

        /// <summary>
        /// 省份，运营商，国家或地区汇总数据列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataInfoList")]
        public ProIspPlaySumInfo[] DataInfoList{ get; set; }

        /// <summary>
        /// 下载速度，单位：MB/s，计算方式：总流量/总时长。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvgFluxPerSecond")]
        public float? AvgFluxPerSecond{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalFlux", this.TotalFlux);
            this.SetParamSimple(map, prefix + "TotalRequest", this.TotalRequest);
            this.SetParamSimple(map, prefix + "StatType", this.StatType);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNum", this.PageNum);
            this.SetParamSimple(map, prefix + "TotalNum", this.TotalNum);
            this.SetParamSimple(map, prefix + "TotalPage", this.TotalPage);
            this.SetParamArrayObj(map, prefix + "DataInfoList.", this.DataInfoList);
            this.SetParamSimple(map, prefix + "AvgFluxPerSecond", this.AvgFluxPerSecond);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

