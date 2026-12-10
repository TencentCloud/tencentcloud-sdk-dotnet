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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class DescribeSlowLogDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例 ID。可通过 [DescribeDBInstances](https://cloud.tencent.com/document/product/236/15872) 接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 开始时间戳。例如 1585142640。
        /// 说明：此参数单位为秒的时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// 结束时间戳。例如 1585142640。
        /// 说明：此参数单位为秒的时间戳。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// 客户端 Host 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserHosts")]
        public string[] UserHosts{ get; set; }

        /// <summary>
        /// 客户端 用户名 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserNames")]
        public string[] UserNames{ get; set; }

        /// <summary>
        /// 访问的 数据库 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataBases")]
        public string[] DataBases{ get; set; }

        /// <summary>
        /// 排序字段，当前支持字段及含义如下，默认值为 Timestamp。
        /// 1. Timestamp：SQL 的执行时间
        /// 2. QueryTime：SQL 的执行时长（秒）
        /// 3. LockTime：锁时长（秒）
        /// 4. RowsExamined：扫描行数
        /// 5. RowsSent：结果集行数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SortBy")]
        public string SortBy{ get; set; }

        /// <summary>
        /// 升序还是降序排列。当前支持值为 ASC - 升序，DESC - 降序 ，默认值为 ASC。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// 偏移量，默认为0，最大为9999。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 一次性返回的记录数量，默认为100，最大为800。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 仅在实例为主实例或者灾备实例时生效，可选值：slave，代表拉取从机的日志。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstType")]
        public string InstType{ get; set; }

        /// <summary>
        /// 节点ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpResourceId")]
        public string OpResourceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArraySimple(map, prefix + "UserHosts.", this.UserHosts);
            this.SetParamArraySimple(map, prefix + "UserNames.", this.UserNames);
            this.SetParamArraySimple(map, prefix + "DataBases.", this.DataBases);
            this.SetParamSimple(map, prefix + "SortBy", this.SortBy);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "InstType", this.InstType);
            this.SetParamSimple(map, prefix + "OpResourceId", this.OpResourceId);
        }
    }
}

