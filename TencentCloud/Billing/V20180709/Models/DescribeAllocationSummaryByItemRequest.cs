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

namespace TencentCloud.Billing.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeAllocationSummaryByItemRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数量，最大值为1000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>分页偏移量，Offset=0表示第一页，如果Limit=100，则Offset=100表示第二页，Offset=200表示第三页，以此类推</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>账单月份，格式为2024-02，不传默认当前月</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Month")]
        public string Month{ get; set; }

        /// <summary>
        /// <p>统计周期，枚举值如下<br>month - 月<br>day - 日</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodType")]
        public string PeriodType{ get; set; }

        /// <summary>
        /// <p>分账单元唯一标识，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TreeNodeUniqKeys")]
        public string[] TreeNodeUniqKeys{ get; set; }

        /// <summary>
        /// <p>排序字段，枚举值如下：<br>RiTimeSpan - 预留实例抵扣时长<br>ExtendPayAmount1 - 预留实例抵扣组件原价<br>RealCost - 折后总价<br>CashPayAmount - 现金金额<br>VoucherPayAmount - 代金券金额<br>IncentivePayAmount - 赠送金金额<br>TransferPayAmount -分成金金额<br>Cost - 组件原价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sort")]
        public string Sort{ get; set; }

        /// <summary>
        /// <p>排序类型，枚举值如下：<br>asc - 升序<br>desc - 降序</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortType")]
        public string SortType{ get; set; }

        /// <summary>
        /// <p>日期，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillDates")]
        public string[] BillDates{ get; set; }

        /// <summary>
        /// <p>产品编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessCodes")]
        public string[] BusinessCodes{ get; set; }

        /// <summary>
        /// <p>使用者UIN，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUins")]
        public string[] OwnerUins{ get; set; }

        /// <summary>
        /// <p>操作者UIN，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OperateUins")]
        public string[] OperateUins{ get; set; }

        /// <summary>
        /// <p>计费模式编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayModes")]
        public string[] PayModes{ get; set; }

        /// <summary>
        /// <p>交易类型编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionTypes")]
        public string[] ActionTypes{ get; set; }

        /// <summary>
        /// <p>子产品编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductCodes")]
        public string[] ProductCodes{ get; set; }

        /// <summary>
        /// <p>地域ID，用作筛选。可通过 DescribeAllocationBillConditions 接口返回的 Region 地域筛选列表获取，或在控制台地域列表查看</p><p>取值参考：<a href="https://cloud.tencent.com/document/api/555/104185">DescribeAllocationBillConditions</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionIds")]
        public string[] RegionIds{ get; set; }

        /// <summary>
        /// <p>可用区ID，用作筛选。可通过 DescribeAllocationBillConditions 接口返回的 Zone 可用区筛选列表获取，或在控制台可用区列表查看</p><p>取值参考：<a href="https://cloud.tencent.com/document/api/555/104185">DescribeAllocationBillConditions</a></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public string[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>实例类型编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceTypes")]
        public string[] InstanceTypes{ get; set; }

        /// <summary>
        /// <p>标签，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public string[] Tag{ get; set; }

        /// <summary>
        /// <p>组件类型编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentCodes")]
        public string[] ComponentCodes{ get; set; }

        /// <summary>
        /// <p>组件名称编码，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemCodes")]
        public string[] ItemCodes{ get; set; }

        /// <summary>
        /// <p>模糊搜索：支持标签、资源id、资源别名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchKey")]
        public string SearchKey{ get; set; }

        /// <summary>
        /// <p>项目ID，用作筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public ulong?[] ProjectIds{ get; set; }

        /// <summary>
        /// <p>费用归集类型，枚举值如下：<br>0 - 分摊<br>1 - 归集<br>-1 - 未分配</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllocationType")]
        public long?[] AllocationType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Month", this.Month);
            this.SetParamSimple(map, prefix + "PeriodType", this.PeriodType);
            this.SetParamArraySimple(map, prefix + "TreeNodeUniqKeys.", this.TreeNodeUniqKeys);
            this.SetParamSimple(map, prefix + "Sort", this.Sort);
            this.SetParamSimple(map, prefix + "SortType", this.SortType);
            this.SetParamArraySimple(map, prefix + "BillDates.", this.BillDates);
            this.SetParamArraySimple(map, prefix + "BusinessCodes.", this.BusinessCodes);
            this.SetParamArraySimple(map, prefix + "OwnerUins.", this.OwnerUins);
            this.SetParamArraySimple(map, prefix + "OperateUins.", this.OperateUins);
            this.SetParamArraySimple(map, prefix + "PayModes.", this.PayModes);
            this.SetParamArraySimple(map, prefix + "ActionTypes.", this.ActionTypes);
            this.SetParamArraySimple(map, prefix + "ProductCodes.", this.ProductCodes);
            this.SetParamArraySimple(map, prefix + "RegionIds.", this.RegionIds);
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamArraySimple(map, prefix + "InstanceTypes.", this.InstanceTypes);
            this.SetParamArraySimple(map, prefix + "Tag.", this.Tag);
            this.SetParamArraySimple(map, prefix + "ComponentCodes.", this.ComponentCodes);
            this.SetParamArraySimple(map, prefix + "ItemCodes.", this.ItemCodes);
            this.SetParamSimple(map, prefix + "SearchKey", this.SearchKey);
            this.SetParamArraySimple(map, prefix + "ProjectIds.", this.ProjectIds);
            this.SetParamArraySimple(map, prefix + "AllocationType.", this.AllocationType);
        }
    }
}

