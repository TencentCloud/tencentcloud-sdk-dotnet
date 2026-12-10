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

namespace TencentCloud.Cloudaudit.V20190319.Models
{
    using System.Collections.Generic;

    public class DescribeAuditTrackResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 跟踪集名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 跟踪事件类型（读：Read；写：Write；全部：*）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionType")]
        public string ActionType{ get; set; }

        /// <summary>
        /// 跟踪事件所属产品（如：cos，全部：*）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// 跟踪集状态（未开启：0；开启：1）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 跟踪事件接口名列表（全部：[*]）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventNames")]
        public string[] EventNames{ get; set; }

        /// <summary>
        /// 数据投递存储（目前支持 cos、cls）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public Storage Storage{ get; set; }

        /// <summary>
        /// 跟踪集创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 是否开启将集团成员操作日志投递到集团管理账号或者可信服务管理账号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrackForAllMembers")]
        public ulong? TrackForAllMembers{ get; set; }

        /// <summary>
        /// 数据投递过滤条件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter Filters{ get; set; }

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
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ActionType", this.ActionType);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArraySimple(map, prefix + "EventNames.", this.EventNames);
            this.SetParamObj(map, prefix + "Storage.", this.Storage);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "TrackForAllMembers", this.TrackForAllMembers);
            this.SetParamObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

