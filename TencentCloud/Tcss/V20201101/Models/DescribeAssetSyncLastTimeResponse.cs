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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class DescribeAssetSyncLastTimeResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 资产最近同步时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetSyncLastTime")]
        public string AssetSyncLastTime{ get; set; }

        /// <summary>
        /// 任务状态
        /// PENDING:待处理
        /// PROCESSING:处理中
        /// PROCESSED:已完成
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public string TaskStatus{ get; set; }

        /// <summary>
        /// 任务进度(百分比)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskProcess")]
        public long? TaskProcess{ get; set; }

        /// <summary>
        /// 失败主机数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedHostCount")]
        public ulong? FailedHostCount{ get; set; }

        /// <summary>
        /// 任务id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public ulong? TaskId{ get; set; }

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
            this.SetParamSimple(map, prefix + "AssetSyncLastTime", this.AssetSyncLastTime);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamSimple(map, prefix + "TaskProcess", this.TaskProcess);
            this.SetParamSimple(map, prefix + "FailedHostCount", this.FailedHostCount);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

