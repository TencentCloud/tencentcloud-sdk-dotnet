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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class DescribeFileBackupSourcesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>过滤条件容器。支持 Name：backup-source-id（bs-xxx 视图ID 单查详情模式，非 bs- 前缀 PARAM_ERROR，凭证字段一律为空）/ cloud-resource-id（腾讯云资源 ID 精确过滤，如cfs-xxx，命中注册行 cloudResourceId 列）/ resource-type（CFS_AGENT / LOCAL_CVM_AGENT / LOCAL_CFS_AGENT / LOCAL_COS_AGENT，非法值 PARAM_ERROR）/backup-type（备份类型大类综合过滤，CVM/CFS/COS，映 resource-type 组合：CFS→CFS_AGENT+LOCAL_CFS_AGENT与 resource-type 同传取交集，非法值 PARAM_ERROR）/backup-source-name（资源名称模糊匹配，与出 BackupSourceName 对齐；多关键词 OR，每个关键词 LIK 模糊匹配）；非法 Name 一律 PARAM_ERROR。</p><p>说明：单个过滤条件的 Values 数量上限为 100，超出将返回 InvalidParameterValue.LimitExceeded。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public FilterModel[] Filters{ get; set; }

        /// <summary>
        /// <p>偏移量，默认0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>返回数量，默认20，最大100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// <p>排序方式</p><p>枚举值：</p><ul><li>ASC： 升序排序</li><li>DESC： 降序排序</li></ul><p>默认值：DESC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public string Order{ get; set; }

        /// <summary>
        /// <p>排序字段</p><p>枚举值：</p><ul><li>CREATE_TIME： 创建时间</li></ul><p>默认值：CREATE_TIME</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
        }
    }
}

