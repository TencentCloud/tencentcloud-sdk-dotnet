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

namespace TencentCloud.Gme.V20180711.Models
{
    using System.Collections.Generic;

    public class DescribeScanResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 业务返回码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// 数据唯一 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataId")]
        public string DataId{ get; set; }

        /// <summary>
        /// 检测完成的时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanFinishTime")]
        public ulong? ScanFinishTime{ get; set; }

        /// <summary>
        /// 是否违规
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HitFlag")]
        public bool? HitFlag{ get; set; }

        /// <summary>
        /// 是否为流
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Live")]
        public bool? Live{ get; set; }

        /// <summary>
        /// 业务返回描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Msg")]
        public string Msg{ get; set; }

        /// <summary>
        /// 检测结果，Code 为 0 时返回
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPiece")]
        public ScanPiece[] ScanPiece{ get; set; }

        /// <summary>
        /// 提交检测的时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanStartTime")]
        public ulong? ScanStartTime{ get; set; }

        /// <summary>
        /// 语音检测场景，对应请求时的 Scene
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scenes")]
        public string[] Scenes{ get; set; }

        /// <summary>
        /// 语音检测任务 ID，由后台分配
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 文件或接流地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 检测任务执行结果状态，分别为：
        /// <li>Start: 任务开始</li>
        /// <li>Success: 成功结束</li>
        /// <li>Error: 异常</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 提交检测的应用 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizId")]
        public ulong? BizId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "DataId", this.DataId);
            this.SetParamSimple(map, prefix + "ScanFinishTime", this.ScanFinishTime);
            this.SetParamSimple(map, prefix + "HitFlag", this.HitFlag);
            this.SetParamSimple(map, prefix + "Live", this.Live);
            this.SetParamSimple(map, prefix + "Msg", this.Msg);
            this.SetParamArrayObj(map, prefix + "ScanPiece.", this.ScanPiece);
            this.SetParamSimple(map, prefix + "ScanStartTime", this.ScanStartTime);
            this.SetParamArraySimple(map, prefix + "Scenes.", this.Scenes);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "BizId", this.BizId);
        }
    }
}

