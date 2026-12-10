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

namespace TencentCloud.Mariadb.V20170312.Models
{
    using System.Collections.Generic;

    public class DCNReplicaConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DCN 运行状态，START为正常运行，STOP为暂停
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoReplicationMode")]
        public string RoReplicationMode{ get; set; }

        /// <summary>
        /// 延迟复制的类型，DEFAULT为正常，DUE_TIME为指定时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelayReplicationType")]
        public string DelayReplicationType{ get; set; }

        /// <summary>
        /// 延迟复制的指定时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DueTime")]
        public string DueTime{ get; set; }

        /// <summary>
        /// 延迟复制时的延迟秒数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReplicationDelay")]
        public long? ReplicationDelay{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoReplicationMode", this.RoReplicationMode);
            this.SetParamSimple(map, prefix + "DelayReplicationType", this.DelayReplicationType);
            this.SetParamSimple(map, prefix + "DueTime", this.DueTime);
            this.SetParamSimple(map, prefix + "ReplicationDelay", this.ReplicationDelay);
        }
    }
}

