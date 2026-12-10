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

namespace TencentCloud.Ms.V20180408.Models
{
    using System.Collections.Generic;

    public class PlanInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Dex分离，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetFile")]
        public string SetFile{ get; set; }

        /// <summary>
        /// apk大小优化，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApkSizeOpt")]
        public ulong? ApkSizeOpt{ get; set; }

        /// <summary>
        /// Dex加固，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dex")]
        public ulong? Dex{ get; set; }

        /// <summary>
        /// So加固，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("So")]
        public ulong? So{ get; set; }

        /// <summary>
        /// 数据收集，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bugly")]
        public ulong? Bugly{ get; set; }

        /// <summary>
        /// 防止重打包，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiRepack")]
        public ulong? AntiRepack{ get; set; }

        /// <summary>
        /// 内存保护，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Db")]
        public ulong? Db{ get; set; }

        /// <summary>
        /// So文件信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoInfo")]
        public SoInfo SoInfo{ get; set; }

        /// <summary>
        /// vmp，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiVMP")]
        public ulong? AntiVMP{ get; set; }

        /// <summary>
        /// 保护so的强度，
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoType")]
        public string[] SoType{ get; set; }

        /// <summary>
        /// 防日志泄漏，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiLogLeak")]
        public ulong? AntiLogLeak{ get; set; }

        /// <summary>
        /// 资源防篡改，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiAssets")]
        public ulong? AntiAssets{ get; set; }

        /// <summary>
        /// 防止截屏，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiScreenshot")]
        public ulong? AntiScreenshot{ get; set; }

        /// <summary>
        /// SSL证书防窃取，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiSSL")]
        public ulong? AntiSSL{ get; set; }

        /// <summary>
        /// Dex签名校验，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSign")]
        public string FileSign{ get; set; }

        /// <summary>
        /// root检测，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiRoot")]
        public string AntiRoot{ get; set; }

        /// <summary>
        /// Dex分离，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SeperateDex")]
        [System.Obsolete]
        public ulong? SeperateDex{ get; set; }

        /// <summary>
        /// Dex签名校验，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DexSig")]
        [System.Obsolete]
        public ulong? DexSig{ get; set; }

        /// <summary>
        /// root检测，0关闭，1开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AntiQemuRoot")]
        [System.Obsolete]
        public ulong? AntiQemuRoot{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SetFile", this.SetFile);
            this.SetParamSimple(map, prefix + "ApkSizeOpt", this.ApkSizeOpt);
            this.SetParamSimple(map, prefix + "Dex", this.Dex);
            this.SetParamSimple(map, prefix + "So", this.So);
            this.SetParamSimple(map, prefix + "Bugly", this.Bugly);
            this.SetParamSimple(map, prefix + "AntiRepack", this.AntiRepack);
            this.SetParamSimple(map, prefix + "Db", this.Db);
            this.SetParamObj(map, prefix + "SoInfo.", this.SoInfo);
            this.SetParamSimple(map, prefix + "AntiVMP", this.AntiVMP);
            this.SetParamArraySimple(map, prefix + "SoType.", this.SoType);
            this.SetParamSimple(map, prefix + "AntiLogLeak", this.AntiLogLeak);
            this.SetParamSimple(map, prefix + "AntiAssets", this.AntiAssets);
            this.SetParamSimple(map, prefix + "AntiScreenshot", this.AntiScreenshot);
            this.SetParamSimple(map, prefix + "AntiSSL", this.AntiSSL);
            this.SetParamSimple(map, prefix + "FileSign", this.FileSign);
            this.SetParamSimple(map, prefix + "AntiRoot", this.AntiRoot);
            this.SetParamSimple(map, prefix + "SeperateDex", this.SeperateDex);
            this.SetParamSimple(map, prefix + "DexSig", this.DexSig);
            this.SetParamSimple(map, prefix + "AntiQemuRoot", this.AntiQemuRoot);
        }
    }
}

