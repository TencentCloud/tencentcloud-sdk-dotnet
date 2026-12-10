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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeDspmBackupSettingResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>备份日志保留时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupLogSaveTime")]
        public long? BackupLogSaveTime{ get; set; }

        /// <summary>
        /// <p>恢复日志保留时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RestoreLogSaveTime")]
        public long? RestoreLogSaveTime{ get; set; }

        /// <summary>
        /// <p>日志最大生命周期限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogMaxSaveTime")]
        public long? LogMaxSaveTime{ get; set; }

        /// <summary>
        /// <p>在线日志最大天数限制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlineLogMaxSaveTime")]
        public long? OnlineLogMaxSaveTime{ get; set; }

        /// <summary>
        /// <p>最大在线日志条数，单位是：个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxOnlineLogCount")]
        public long? MaxOnlineLogCount{ get; set; }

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
            this.SetParamSimple(map, prefix + "BackupLogSaveTime", this.BackupLogSaveTime);
            this.SetParamSimple(map, prefix + "RestoreLogSaveTime", this.RestoreLogSaveTime);
            this.SetParamSimple(map, prefix + "LogMaxSaveTime", this.LogMaxSaveTime);
            this.SetParamSimple(map, prefix + "OnlineLogMaxSaveTime", this.OnlineLogMaxSaveTime);
            this.SetParamSimple(map, prefix + "MaxOnlineLogCount", this.MaxOnlineLogCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

