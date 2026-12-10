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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class StartCmdInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 启动命令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartCmd")]
        public string StartCmd{ get; set; }

        /// <summary>
        /// ps启动命令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PsStartCmd")]
        public string PsStartCmd{ get; set; }

        /// <summary>
        /// worker启动命令
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkerStartCmd")]
        public string WorkerStartCmd{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartCmd", this.StartCmd);
            this.SetParamSimple(map, prefix + "PsStartCmd", this.PsStartCmd);
            this.SetParamSimple(map, prefix + "WorkerStartCmd", this.WorkerStartCmd);
        }
    }
}

