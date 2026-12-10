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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class DescribeListBGPInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 页起始偏移，取值为(页码-1)*一页条数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 一页条数，当Limit=0时，默认一页条数为20;最大取值为100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// IP搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterIp")]
        public string FilterIp{ get; set; }

        /// <summary>
        /// 资产实例ID搜索，例如，bgp-00000001
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterInstanceId")]
        public string FilterInstanceId{ get; set; }

        /// <summary>
        /// 地域搜索，例如，ap-guangzhou
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterRegion")]
        public string FilterRegion{ get; set; }

        /// <summary>
        /// 名称搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterName")]
        public string FilterName{ get; set; }

        /// <summary>
        /// 按照线路搜索, 1: BGP; 2: 三网
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterLine")]
        public ulong? FilterLine{ get; set; }

        /// <summary>
        /// 状态搜索，idle：运行中；attacking：攻击中；blocking：封堵中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterStatus")]
        public string FilterStatus{ get; set; }

        /// <summary>
        /// 高防包绑定状态搜索，bounding：绑定中； failed：绑定失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterBoundStatus")]
        public string FilterBoundStatus{ get; set; }

        /// <summary>
        /// 实例id数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterInstanceIdList")]
        public string[] FilterInstanceIdList{ get; set; }

        /// <summary>
        /// 企业版搜索,  1：包含重保护航套餐下的企业版列表, 2: 不包含重保护航套餐的企业版列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterEnterpriseFlag")]
        public ulong? FilterEnterpriseFlag{ get; set; }

        /// <summary>
        /// 轻量版搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterLightFlag")]
        public ulong? FilterLightFlag{ get; set; }

        /// <summary>
        /// 定制版搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterChannelFlag")]
        public ulong? FilterChannelFlag{ get; set; }

        /// <summary>
        /// 标签搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTag")]
        public TagFilter FilterTag{ get; set; }

        /// <summary>
        /// 试用资源搜索，1: 应急防护资源；2：PLG试用资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTrialFlag")]
        public ulong? FilterTrialFlag{ get; set; }

        /// <summary>
        /// 重保护航搜索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterConvoy")]
        public ulong? FilterConvoy{ get; set; }

        /// <summary>
        /// 默认false；接口传true，返回数据中不包含高级信息，高级信息包含：InstanceList[0].Usage。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeAdvancedInfo")]
        public bool? ExcludeAdvancedInfo{ get; set; }

        /// <summary>
        /// 资产IP数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterAssetIpList")]
        public string[] FilterAssetIpList{ get; set; }

        /// <summary>
        /// 是否包含基础防护增强版 0: 不包含 1: 包含
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterBasicPlusFlag")]
        public ulong? FilterBasicPlusFlag{ get; set; }

        /// <summary>
        /// 是否标准版2.0 0: 包含标准版2.0 0 1: 只查询标准版2.0 0 2: 不查标准版2.0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterPlanCntFlag")]
        public ulong? FilterPlanCntFlag{ get; set; }

        /// <summary>
        /// 是否跨区域产品 0: 不包含跨区域产品 1: 中国大陆跨区域产品 2: 非中国大陆跨区域产品 3: 包含全部
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterTransRegionFlag")]
        public ulong? FilterTransRegionFlag{ get; set; }

        /// <summary>
        /// ZoneID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FilterZoneIdList")]
        public long?[] FilterZoneIdList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "FilterIp", this.FilterIp);
            this.SetParamSimple(map, prefix + "FilterInstanceId", this.FilterInstanceId);
            this.SetParamSimple(map, prefix + "FilterRegion", this.FilterRegion);
            this.SetParamSimple(map, prefix + "FilterName", this.FilterName);
            this.SetParamSimple(map, prefix + "FilterLine", this.FilterLine);
            this.SetParamSimple(map, prefix + "FilterStatus", this.FilterStatus);
            this.SetParamSimple(map, prefix + "FilterBoundStatus", this.FilterBoundStatus);
            this.SetParamArraySimple(map, prefix + "FilterInstanceIdList.", this.FilterInstanceIdList);
            this.SetParamSimple(map, prefix + "FilterEnterpriseFlag", this.FilterEnterpriseFlag);
            this.SetParamSimple(map, prefix + "FilterLightFlag", this.FilterLightFlag);
            this.SetParamSimple(map, prefix + "FilterChannelFlag", this.FilterChannelFlag);
            this.SetParamObj(map, prefix + "FilterTag.", this.FilterTag);
            this.SetParamSimple(map, prefix + "FilterTrialFlag", this.FilterTrialFlag);
            this.SetParamSimple(map, prefix + "FilterConvoy", this.FilterConvoy);
            this.SetParamSimple(map, prefix + "ExcludeAdvancedInfo", this.ExcludeAdvancedInfo);
            this.SetParamArraySimple(map, prefix + "FilterAssetIpList.", this.FilterAssetIpList);
            this.SetParamSimple(map, prefix + "FilterBasicPlusFlag", this.FilterBasicPlusFlag);
            this.SetParamSimple(map, prefix + "FilterPlanCntFlag", this.FilterPlanCntFlag);
            this.SetParamSimple(map, prefix + "FilterTransRegionFlag", this.FilterTransRegionFlag);
            this.SetParamArraySimple(map, prefix + "FilterZoneIdList.", this.FilterZoneIdList);
        }
    }
}

