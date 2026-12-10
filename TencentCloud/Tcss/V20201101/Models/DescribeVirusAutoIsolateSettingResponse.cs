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

    public class DescribeVirusAutoIsolateSettingResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 自动隔离开关(true:开 false:关)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoIsolateSwitch")]
        public bool? AutoIsolateSwitch{ get; set; }

        /// <summary>
        /// 是否中断隔离文件关联的进程(true:是 false:否)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsKillProgress")]
        public bool? IsKillProgress{ get; set; }

        /// <summary>
        /// 用户用户自定义开关
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAutoIsolateKillSwitch")]
        public bool? UserAutoIsolateKillSwitch{ get; set; }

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
            this.SetParamSimple(map, prefix + "AutoIsolateSwitch", this.AutoIsolateSwitch);
            this.SetParamSimple(map, prefix + "IsKillProgress", this.IsKillProgress);
            this.SetParamSimple(map, prefix + "UserAutoIsolateKillSwitch", this.UserAutoIsolateKillSwitch);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

