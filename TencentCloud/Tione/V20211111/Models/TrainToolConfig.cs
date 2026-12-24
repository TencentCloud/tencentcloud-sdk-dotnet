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

    public class TrainToolConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启 Hang 检测</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHangMonitor")]
        public bool? EnableHangMonitor{ get; set; }

        /// <summary>
        /// <p>Hang 检测的节点列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HangMonitorNodes")]
        public string[] HangMonitorNodes{ get; set; }

        /// <summary>
        /// <p>Hang 超时时间</p><p>取值范围：[1, 14400]</p><p>单位：分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogHangTimeoutInMinute")]
        public ulong? LogHangTimeoutInMinute{ get; set; }

        /// <summary>
        /// <p>是否开启训练诊断</p><p>默认值：false</p><p>只能在创建任务时指定，运行中不可修改；任务重启沿用创建时的值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableProfiling")]
        public bool? EnableProfiling{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnableHangMonitor", this.EnableHangMonitor);
            this.SetParamArraySimple(map, prefix + "HangMonitorNodes.", this.HangMonitorNodes);
            this.SetParamSimple(map, prefix + "LogHangTimeoutInMinute", this.LogHangTimeoutInMinute);
            this.SetParamSimple(map, prefix + "EnableProfiling", this.EnableProfiling);
        }
    }
}

