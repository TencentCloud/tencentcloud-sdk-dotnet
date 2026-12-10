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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class RollBackClusterRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>回档策略 timeRollback-按时间点回档 snapRollback-按备份文件回档</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollbackStrategy")]
        public string RollbackStrategy{ get; set; }

        /// <summary>
        /// <p>备份文件ID。<br>回档策略为按备份文件回档时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollbackId")]
        public ulong? RollbackId{ get; set; }

        /// <summary>
        /// <p>期望回档时间。<br>回档策略为timeRollback按时间点回档时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectTime")]
        public string ExpectTime{ get; set; }

        /// <summary>
        /// <p>期望阈值（已废弃）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpectTimeThresh")]
        public ulong? ExpectTimeThresh{ get; set; }

        /// <summary>
        /// <p>回档数据库列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollbackDatabases")]
        public RollbackDatabase[] RollbackDatabases{ get; set; }

        /// <summary>
        /// <p>回档数据库表列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollbackTables")]
        public RollbackTable[] RollbackTables{ get; set; }

        /// <summary>
        /// <p>按时间点回档模式，full: 普通; db: 快速; table: 极速  （默认是普通）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RollbackMode")]
        public string RollbackMode{ get; set; }

        /// <summary>
        /// <p>保险箱id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VaultId")]
        public string VaultId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "RollbackStrategy", this.RollbackStrategy);
            this.SetParamSimple(map, prefix + "RollbackId", this.RollbackId);
            this.SetParamSimple(map, prefix + "ExpectTime", this.ExpectTime);
            this.SetParamSimple(map, prefix + "ExpectTimeThresh", this.ExpectTimeThresh);
            this.SetParamArrayObj(map, prefix + "RollbackDatabases.", this.RollbackDatabases);
            this.SetParamArrayObj(map, prefix + "RollbackTables.", this.RollbackTables);
            this.SetParamSimple(map, prefix + "RollbackMode", this.RollbackMode);
            this.SetParamSimple(map, prefix + "VaultId", this.VaultId);
        }
    }
}

