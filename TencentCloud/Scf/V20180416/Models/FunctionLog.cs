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

namespace TencentCloud.Scf.V20180416.Models
{
    using System.Collections.Generic;

    public class FunctionLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 函数的名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FunctionName")]
        public string FunctionName{ get; set; }

        /// <summary>
        /// 函数执行完成后的返回值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetMsg")]
        public string RetMsg{ get; set; }

        /// <summary>
        /// 执行该函数对应的requestId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }

        /// <summary>
        /// 函数开始执行时的时间点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// 函数执行结果，如果是 0 表示执行成功，2表示函数运行中，3表示函数执行中断，其他值表示失败
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetCode")]
        public long? RetCode{ get; set; }

        /// <summary>
        /// 函数调用是否结束，如果是 1 表示执行结束，其他值表示调用异常
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeFinished")]
        public long? InvokeFinished{ get; set; }

        /// <summary>
        /// 函数执行耗时，单位为 ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public float? Duration{ get; set; }

        /// <summary>
        /// 函数计费时间，根据 duration 向上取最近的 100ms，单位为ms
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillDuration")]
        public long? BillDuration{ get; set; }

        /// <summary>
        /// 函数执行时消耗实际内存大小，单位为 Byte
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemUsage")]
        public long? MemUsage{ get; set; }

        /// <summary>
        /// 函数执行过程中的日志输出
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Log")]
        public string Log{ get; set; }

        /// <summary>
        /// 日志等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        [System.Obsolete]
        public string Level{ get; set; }

        /// <summary>
        /// 日志来源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        [System.Obsolete]
        public string Source{ get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryNum")]
        public ulong? RetryNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FunctionName", this.FunctionName);
            this.SetParamSimple(map, prefix + "RetMsg", this.RetMsg);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "RetCode", this.RetCode);
            this.SetParamSimple(map, prefix + "InvokeFinished", this.InvokeFinished);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "BillDuration", this.BillDuration);
            this.SetParamSimple(map, prefix + "MemUsage", this.MemUsage);
            this.SetParamSimple(map, prefix + "Log", this.Log);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Source", this.Source);
            this.SetParamSimple(map, prefix + "RetryNum", this.RetryNum);
        }
    }
}

