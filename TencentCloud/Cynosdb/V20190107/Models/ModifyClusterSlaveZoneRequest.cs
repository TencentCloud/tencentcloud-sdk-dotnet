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

    public class ModifyClusterSlaveZoneRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>旧备可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OldSlaveZone")]
        public string OldSlaveZone{ get; set; }

        /// <summary>
        /// <p>新备可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewSlaveZone")]
        public string NewSlaveZone{ get; set; }

        /// <summary>
        /// <p>binlog同步方式。默认值：async。可选值：sync、semisync、async</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BinlogSyncWay")]
        public string BinlogSyncWay{ get; set; }

        /// <summary>
        /// <p>半同步超时时间，单位ms。为保证业务稳定性，半同步复制存在退化逻辑，当主可用区集群在等待备可用区集群确认事务时若超过该超时时间，复制方式将降为异步复制。最低设置为1000ms，最高支持4294967295ms，默认10000ms。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemiSyncTimeout")]
        public long? SemiSyncTimeout{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "OldSlaveZone", this.OldSlaveZone);
            this.SetParamSimple(map, prefix + "NewSlaveZone", this.NewSlaveZone);
            this.SetParamSimple(map, prefix + "BinlogSyncWay", this.BinlogSyncWay);
            this.SetParamSimple(map, prefix + "SemiSyncTimeout", this.SemiSyncTimeout);
        }
    }
}

