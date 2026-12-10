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

namespace TencentCloud.Ocr.V20181119.Models
{
    using System.Collections.Generic;

    public class RecognizeEncryptedIDCardOCRResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>姓名（人像面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>性别（人像面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sex")]
        public string Sex{ get; set; }

        /// <summary>
        /// <p>民族（人像面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nation")]
        public string Nation{ get; set; }

        /// <summary>
        /// <p>出生日期（人像面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Birth")]
        public string Birth{ get; set; }

        /// <summary>
        /// <p>地址（人像面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// <p>身份证号（人像面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdNum")]
        public string IdNum{ get; set; }

        /// <summary>
        /// <p>发证机关（国徽面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Authority")]
        public string Authority{ get; set; }

        /// <summary>
        /// <p>证件有效期（国徽面）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidDate")]
        public string ValidDate{ get; set; }

        /// <summary>
        /// <p>扩展信息，不请求则不返回，具体输入参考示例3和示例4。<br>IdCard，裁剪后身份证照片的base64编码，请求 Config.CropIdCard 时返回；<br>Portrait，身份证头像照片的base64编码，请求 Config.CropPortrait 时返回；<br>Quality，图片质量分数，请求 Config.Quality 时返回（取值范围：0 ~ 100，分数越低越模糊，建议阈值≥50）;<br>BorderCodeValue，身份证边框不完整告警阈值分数，请求 Config.BorderCheckWarn时返回（取值范围：0 ~ 100，分数越低边框遮挡可能性越低，建议阈值≤50）;<br>WarnInfos，告警信息，Code 告警码列表和释义：<br>-9100 身份证有效日期不合法告警，<br>-9101 身份证边框不完整告警，<br>-9102 身份证复印件告警（黑白及彩色复印件）,<br>-9108 身份证复印件告警（仅黑白复印件），<br>-9103 身份证翻拍告警，<br>-9105 身份证框内遮挡告警，<br>-9104 临时身份证告警，<br>-9106 身份证疑似存在PS痕迹告警，<br>-9107 身份证反光告警，<br>-9110 电子身份证告警，<br>-9111 水印告警（仅CardWarnType参数为Advanced时），</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedInfo")]
        public string AdvancedInfo{ get; set; }

        /// <summary>
        /// <p>反光点覆盖区域详情结果，具体内容请点击左侧链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReflectDetailInfos")]
        public ReflectDetailInfo[] ReflectDetailInfos{ get; set; }

        /// <summary>
        /// <p>加密后的数据（Base64编码）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptedBody")]
        public string EncryptedBody{ get; set; }

        /// <summary>
        /// <p>敏感数据加密信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encryption")]
        public Encryption Encryption{ get; set; }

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
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Sex", this.Sex);
            this.SetParamSimple(map, prefix + "Nation", this.Nation);
            this.SetParamSimple(map, prefix + "Birth", this.Birth);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "IdNum", this.IdNum);
            this.SetParamSimple(map, prefix + "Authority", this.Authority);
            this.SetParamSimple(map, prefix + "ValidDate", this.ValidDate);
            this.SetParamSimple(map, prefix + "AdvancedInfo", this.AdvancedInfo);
            this.SetParamArrayObj(map, prefix + "ReflectDetailInfos.", this.ReflectDetailInfos);
            this.SetParamSimple(map, prefix + "EncryptedBody", this.EncryptedBody);
            this.SetParamObj(map, prefix + "Encryption.", this.Encryption);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

