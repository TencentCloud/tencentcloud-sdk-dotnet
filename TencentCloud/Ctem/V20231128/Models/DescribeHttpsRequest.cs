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

namespace TencentCloud.Ctem.V20231128.Models
{
    using System.Collections.Generic;

    public class DescribeHttpsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 企业ID列表，可多选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerIdList")]
        public long?[] CustomerIdList{ get; set; }

        /// <summary>
        /// 是否聚合数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAggregation")]
        public bool? IsAggregation{ get; set; }

        /// <summary>
        /// 是否新增数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public bool? IsNew{ get; set; }

        /// <summary>
        /// 企业ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerId")]
        public long? CustomerId{ get; set; }

        /// <summary>
        /// 分页大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 分页偏移
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 子公司ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnterpriseUidList")]
        public string[] EnterpriseUidList{ get; set; }

        /// <summary>
        /// 数据输出格式：json、file，默认不填为json
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Format")]
        public string Format{ get; set; }

        /// <summary>
        /// 创建时间-开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAtStart")]
        public string CreateAtStart{ get; set; }

        /// <summary>
        /// 创建时间-结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAtEnd")]
        public string CreateAtEnd{ get; set; }

        /// <summary>
        /// 更新时间-开始
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateAtStart")]
        public string UpdateAtStart{ get; set; }

        /// <summary>
        /// 更新时间-结束
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateAtEnd")]
        public string UpdateAtEnd{ get; set; }

        /// <summary>
        /// 查询数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 是否显示被忽略的数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ignored")]
        public bool? Ignored{ get; set; }

        /// <summary>
        /// 是否显示变更
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShowChange")]
        public bool? IsShowChange{ get; set; }

        /// <summary>
        /// 是否仅显示过期风险资产
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HasExpirationRisk")]
        public bool? HasExpirationRisk{ get; set; }

        /// <summary>
        /// 是否只查询离线网站
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlyOffline")]
        public bool? OnlyOffline{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "CustomerIdList.", this.CustomerIdList);
            this.SetParamSimple(map, prefix + "IsAggregation", this.IsAggregation);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "CustomerId", this.CustomerId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArraySimple(map, prefix + "EnterpriseUidList.", this.EnterpriseUidList);
            this.SetParamSimple(map, prefix + "Format", this.Format);
            this.SetParamSimple(map, prefix + "CreateAtStart", this.CreateAtStart);
            this.SetParamSimple(map, prefix + "CreateAtEnd", this.CreateAtEnd);
            this.SetParamSimple(map, prefix + "UpdateAtStart", this.UpdateAtStart);
            this.SetParamSimple(map, prefix + "UpdateAtEnd", this.UpdateAtEnd);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Ignored", this.Ignored);
            this.SetParamSimple(map, prefix + "IsShowChange", this.IsShowChange);
            this.SetParamSimple(map, prefix + "HasExpirationRisk", this.HasExpirationRisk);
            this.SetParamSimple(map, prefix + "OnlyOffline", this.OnlyOffline);
        }
    }
}

