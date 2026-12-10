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

    public class DescribeVirusScanSettingResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否开启定期扫描
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableScan")]
        public bool? EnableScan{ get; set; }

        /// <summary>
        /// 检测周期每隔多少天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cycle")]
        public ulong? Cycle{ get; set; }

        /// <summary>
        /// 扫描开始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeginScanAt")]
        public string BeginScanAt{ get; set; }

        /// <summary>
        /// 扫描全部路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPathAll")]
        public bool? ScanPathAll{ get; set; }

        /// <summary>
        /// 当ScanPathAll为true 生效 0扫描以下路径 1、扫描除以下路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPathType")]
        public ulong? ScanPathType{ get; set; }

        /// <summary>
        /// 超时时长，单位小时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// 扫描范围0容器1主机节点
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanRangeType")]
        public ulong? ScanRangeType{ get; set; }

        /// <summary>
        /// true 全选，false 自选
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanRangeAll")]
        public bool? ScanRangeAll{ get; set; }

        /// <summary>
        /// 自选扫描范围的容器id或者主机id 根据ScanRangeType决定
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanIds")]
        public string[] ScanIds{ get; set; }

        /// <summary>
        /// 自选排除或扫描的地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPath")]
        public string[] ScanPath{ get; set; }

        /// <summary>
        /// 一键检测的超时设置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClickTimeout")]
        public ulong? ClickTimeout{ get; set; }

        /// <summary>
        /// 扫描路径模式：
        /// SCAN_PATH_ALL：全部路径
        /// SCAN_PATH_DEFAULT：默认路径
        /// SCAN_PATH_USER_DEFINE：用户自定义路径
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPathMode")]
        public string ScanPathMode{ get; set; }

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
            this.SetParamSimple(map, prefix + "EnableScan", this.EnableScan);
            this.SetParamSimple(map, prefix + "Cycle", this.Cycle);
            this.SetParamSimple(map, prefix + "BeginScanAt", this.BeginScanAt);
            this.SetParamSimple(map, prefix + "ScanPathAll", this.ScanPathAll);
            this.SetParamSimple(map, prefix + "ScanPathType", this.ScanPathType);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "ScanRangeType", this.ScanRangeType);
            this.SetParamSimple(map, prefix + "ScanRangeAll", this.ScanRangeAll);
            this.SetParamArraySimple(map, prefix + "ScanIds.", this.ScanIds);
            this.SetParamArraySimple(map, prefix + "ScanPath.", this.ScanPath);
            this.SetParamSimple(map, prefix + "ClickTimeout", this.ClickTimeout);
            this.SetParamSimple(map, prefix + "ScanPathMode", this.ScanPathMode);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

