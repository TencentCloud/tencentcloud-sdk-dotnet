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

namespace TencentCloud.Lighthouse.V20200324.Models
{
    using System.Collections.Generic;

    public class Snapshot : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 快照 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotId")]
        public string SnapshotId{ get; set; }

        /// <summary>
        /// 创建此快照的磁盘类型。取值：<li>SYSTEM_DISK：系统盘</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskUsage")]
        public string DiskUsage{ get; set; }

        /// <summary>
        /// 创建此快照的磁盘 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskId")]
        public string DiskId{ get; set; }

        /// <summary>
        /// 创建此快照的磁盘大小，单位 GB。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// 快照名称，用户自定义的快照别名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotName")]
        public string SnapshotName{ get; set; }

        /// <summary>
        /// 快照的状态。取值范围：
        /// <li>NORMAL：正常 </li>
        /// <li>CREATING：创建中</li>
        /// <li>ROLLBACKING：回滚中。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotState")]
        public string SnapshotState{ get; set; }

        /// <summary>
        /// 创建或回滚快照进度百分比，成功后此字段取值为 100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Percent")]
        public long? Percent{ get; set; }

        /// <summary>
        /// 快照的最新操作，只有创建、回滚快照时记录。
        /// 取值如 CreateInstanceSnapshot，RollbackInstanceSnapshot。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestOperation")]
        public string LatestOperation{ get; set; }

        /// <summary>
        /// 快照的最新操作状态，只有创建、回滚快照时记录。
        /// 取值范围：
        /// <li>SUCCESS：表示操作成功</li>
        /// <li>OPERATING：表示操作执行中</li>
        /// <li>FAILED：表示操作失败</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestOperationState")]
        public string LatestOperationState{ get; set; }

        /// <summary>
        /// 快照最新操作的唯一请求 ID，只有创建、回滚快照时记录。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatestOperationRequestId")]
        public string LatestOperationRequestId{ get; set; }

        /// <summary>
        /// 快照的创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 快照绑定的标签列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SnapshotId", this.SnapshotId);
            this.SetParamSimple(map, prefix + "DiskUsage", this.DiskUsage);
            this.SetParamSimple(map, prefix + "DiskId", this.DiskId);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "SnapshotName", this.SnapshotName);
            this.SetParamSimple(map, prefix + "SnapshotState", this.SnapshotState);
            this.SetParamSimple(map, prefix + "Percent", this.Percent);
            this.SetParamSimple(map, prefix + "LatestOperation", this.LatestOperation);
            this.SetParamSimple(map, prefix + "LatestOperationState", this.LatestOperationState);
            this.SetParamSimple(map, prefix + "LatestOperationRequestId", this.LatestOperationRequestId);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

