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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class CommandExecutionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>命令参数；一期为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Args")]
        public string Args{ get; set; }

        /// <summary>
        /// <p>命令名，一期仅支持 goal</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>命令执行状态</p><p>枚举值：</p><ul><li>0： 未指定</li><li>1： 执行中：创建目标后进入执行状态</li><li>2： 已暂停：用户停止生成</li><li>3： 已完成：模型标记目标已达成</li><li>4： 已阻塞：模型标记遇到阻塞或系统熔断</li><li>5： 预算耗尽：执行步数预算耗尽</li><li>6： 失败：Run 执行出错或被审核中断</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>命令结束原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// <p>命令运行步数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Round")]
        public long? Round{ get; set; }

        /// <summary>
        /// <p>命令开始时间（毫秒级时间戳）</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>命令结束时间（毫秒级时间戳）</p><p>参数格式：YYYY-MM-DD hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>命令耗时（毫秒）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ElapsedMs")]
        public string ElapsedMs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Args", this.Args);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamSimple(map, prefix + "Round", this.Round);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ElapsedMs", this.ElapsedMs);
        }
    }
}

