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

namespace TencentCloud.Trro.V20220325.Models
{
    using System.Collections.Generic;

    public class SessionDeviceDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>设备类型：field或remote</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// <p>起始点位时间，单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// <p>结束点位时间，单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// <p>会话ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>码率，单位：kbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rate")]
        public long?[] Rate{ get; set; }

        /// <summary>
        /// <p>帧率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long?[] Fps{ get; set; }

        /// <summary>
        /// <p>丢包率，单位：%</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lost")]
        public float?[] Lost{ get; set; }

        /// <summary>
        /// <p>网络时延，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkLatency")]
        public long?[] NetworkLatency{ get; set; }

        /// <summary>
        /// <p>视频时延，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoLatency")]
        public long?[] VideoLatency{ get; set; }

        /// <summary>
        /// <p>CPU使用率，单位：%</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuUsed")]
        public float?[] CpuUsed{ get; set; }

        /// <summary>
        /// <p>内存使用率，单位：%</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemUsed")]
        public float?[] MemUsed{ get; set; }

        /// <summary>
        /// <p>时间偏移量，单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeOffset")]
        public ulong?[] TimeOffset{ get; set; }

        /// <summary>
        /// <p>项目ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>设备ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceId")]
        public string DeviceId{ get; set; }

        /// <summary>
        /// <p>sdk版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ver")]
        public string Ver{ get; set; }

        /// <summary>
        /// <p>模式(p2p/server)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkMode")]
        public string SdkMode{ get; set; }

        /// <summary>
        /// <p>解码耗时，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecodeCost")]
        public long?[] DecodeCost{ get; set; }

        /// <summary>
        /// <p>【已废弃，使用RenderCost】</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenderConst")]
        [System.Obsolete]
        public long?[] RenderConst{ get; set; }

        /// <summary>
        /// <p>卡顿k100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("K100")]
        public float?[] K100{ get; set; }

        /// <summary>
        /// <p>卡顿k150</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("K150")]
        public float?[] K150{ get; set; }

        /// <summary>
        /// <p>nack请求数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NACK")]
        public long?[] NACK{ get; set; }

        /// <summary>
        /// <p>服务端调控码率,单位：kbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BitRateEstimate")]
        public long?[] BitRateEstimate{ get; set; }

        /// <summary>
        /// <p>宽度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// <p>高度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// <p>编码耗时，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncodeCost")]
        public long?[] EncodeCost{ get; set; }

        /// <summary>
        /// <p>采集耗时，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaptureCost")]
        public long?[] CaptureCost{ get; set; }

        /// <summary>
        /// <p>渲染耗时，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenderCost")]
        public long?[] RenderCost{ get; set; }

        /// <summary>
        /// <p>配置宽度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigWidth")]
        public long? ConfigWidth{ get; set; }

        /// <summary>
        /// <p>配置高度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigHeight")]
        public long? ConfigHeight{ get; set; }

        /// <summary>
        /// <p>平均帧间隔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FrameDelta")]
        public long?[] FrameDelta{ get; set; }

        /// <summary>
        /// <p>最大帧间隔</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFrameDelta")]
        public long?[] MaxFrameDelta{ get; set; }

        /// <summary>
        /// <p>总码率评估,单位：kbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalBitrateEstimate")]
        public long?[] TotalBitrateEstimate{ get; set; }

        /// <summary>
        /// <p>帧间隔大于100ms的卡顿时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lag100Duration")]
        public long?[] Lag100Duration{ get; set; }

        /// <summary>
        /// <p>帧间隔大于150ms的卡顿时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Lag150Duration")]
        public long?[] Lag150Duration{ get; set; }

        /// <summary>
        /// <p>是否开启多网：0 单网，1 多网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiMode")]
        public long? MultiMode{ get; set; }

        /// <summary>
        /// <p>多网卡信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MultiNet")]
        public MultiNet[] MultiNet{ get; set; }

        /// <summary>
        /// <p>现场设备和远端设备消息通道往返延迟</p><p>单位：毫秒ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ControlLatency")]
        public long?[] ControlLatency{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamArraySimple(map, prefix + "Rate.", this.Rate);
            this.SetParamArraySimple(map, prefix + "Fps.", this.Fps);
            this.SetParamArraySimple(map, prefix + "Lost.", this.Lost);
            this.SetParamArraySimple(map, prefix + "NetworkLatency.", this.NetworkLatency);
            this.SetParamArraySimple(map, prefix + "VideoLatency.", this.VideoLatency);
            this.SetParamArraySimple(map, prefix + "CpuUsed.", this.CpuUsed);
            this.SetParamArraySimple(map, prefix + "MemUsed.", this.MemUsed);
            this.SetParamArraySimple(map, prefix + "TimeOffset.", this.TimeOffset);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "DeviceId", this.DeviceId);
            this.SetParamSimple(map, prefix + "Ver", this.Ver);
            this.SetParamSimple(map, prefix + "SdkMode", this.SdkMode);
            this.SetParamArraySimple(map, prefix + "DecodeCost.", this.DecodeCost);
            this.SetParamArraySimple(map, prefix + "RenderConst.", this.RenderConst);
            this.SetParamArraySimple(map, prefix + "K100.", this.K100);
            this.SetParamArraySimple(map, prefix + "K150.", this.K150);
            this.SetParamArraySimple(map, prefix + "NACK.", this.NACK);
            this.SetParamArraySimple(map, prefix + "BitRateEstimate.", this.BitRateEstimate);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamArraySimple(map, prefix + "EncodeCost.", this.EncodeCost);
            this.SetParamArraySimple(map, prefix + "CaptureCost.", this.CaptureCost);
            this.SetParamArraySimple(map, prefix + "RenderCost.", this.RenderCost);
            this.SetParamSimple(map, prefix + "ConfigWidth", this.ConfigWidth);
            this.SetParamSimple(map, prefix + "ConfigHeight", this.ConfigHeight);
            this.SetParamArraySimple(map, prefix + "FrameDelta.", this.FrameDelta);
            this.SetParamArraySimple(map, prefix + "MaxFrameDelta.", this.MaxFrameDelta);
            this.SetParamArraySimple(map, prefix + "TotalBitrateEstimate.", this.TotalBitrateEstimate);
            this.SetParamArraySimple(map, prefix + "Lag100Duration.", this.Lag100Duration);
            this.SetParamArraySimple(map, prefix + "Lag150Duration.", this.Lag150Duration);
            this.SetParamSimple(map, prefix + "MultiMode", this.MultiMode);
            this.SetParamArrayObj(map, prefix + "MultiNet.", this.MultiNet);
            this.SetParamArraySimple(map, prefix + "ControlLatency.", this.ControlLatency);
        }
    }
}

