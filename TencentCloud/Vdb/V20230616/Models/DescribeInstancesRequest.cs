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

namespace TencentCloud.Vdb.V20230616.Models
{
    using System.Collections.Generic;

    public class DescribeInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实例ID数组。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// 实例名称，支持模糊搜索。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceNames")]
        public string[] InstanceNames{ get; set; }

        /// <summary>
        /// 实例模糊搜索字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceKeys")]
        public string[] InstanceKeys{ get; set; }

        /// <summary>
        /// 根据状态获取实例， 为空则获取全部非隔离和非下线的实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string[] Status{ get; set; }

        /// <summary>
        /// 按照引擎筛选实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineNames")]
        [System.Obsolete]
        public string[] EngineNames{ get; set; }

        /// <summary>
        /// 按照版本筛选实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineVersions")]
        public string[] EngineVersions{ get; set; }

        /// <summary>
        /// 按照api版本筛选实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiVersions")]
        public string[] ApiVersions{ get; set; }

        /// <summary>
        /// 按照创建时间筛选实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateAt")]
        public string CreateAt{ get; set; }

        /// <summary>
        /// 按照可用区筛选实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zones")]
        [System.Obsolete]
        public string[] Zones{ get; set; }

        /// <summary>
        /// 排序字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderBy")]
        public string OrderBy{ get; set; }

        /// <summary>
        /// 排序方式。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderDirection")]
        public string OrderDirection{ get; set; }

        /// <summary>
        /// 查询开始位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 列表查询数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 按照标签筛选实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTags")]
        public Tag[] ResourceTags{ get; set; }

        /// <summary>
        /// 任务状态：1-待执行任务；2-密钥更新中；3-网络变更中；4-参数变更中；5-embedding变更中；6-ai套件变更中；7-滚动升级中；8-纵向扩容中；9-纵向缩容中；10-横向扩容中；11-横向缩容中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public long?[] TaskStatus{ get; set; }

        /// <summary>
        /// 根据实例vip搜索实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Networks")]
        public string[] Networks{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamArraySimple(map, prefix + "InstanceNames.", this.InstanceNames);
            this.SetParamArraySimple(map, prefix + "InstanceKeys.", this.InstanceKeys);
            this.SetParamArraySimple(map, prefix + "Status.", this.Status);
            this.SetParamArraySimple(map, prefix + "EngineNames.", this.EngineNames);
            this.SetParamArraySimple(map, prefix + "EngineVersions.", this.EngineVersions);
            this.SetParamArraySimple(map, prefix + "ApiVersions.", this.ApiVersions);
            this.SetParamSimple(map, prefix + "CreateAt", this.CreateAt);
            this.SetParamArraySimple(map, prefix + "Zones.", this.Zones);
            this.SetParamSimple(map, prefix + "OrderBy", this.OrderBy);
            this.SetParamSimple(map, prefix + "OrderDirection", this.OrderDirection);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArrayObj(map, prefix + "ResourceTags.", this.ResourceTags);
            this.SetParamArraySimple(map, prefix + "TaskStatus.", this.TaskStatus);
            this.SetParamArraySimple(map, prefix + "Networks.", this.Networks);
        }
    }
}

